using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using Object = UnityEngine.Object;

namespace UI.Tests
{
    public sealed class ScreenInteractionTests
    {
        private const string RootPath = "Packages/com.alieksieiev.ui/Runtime/Prefabs/UIRoot.prefab";

        private readonly List<GameObject> _prefabs = new List<GameObject>();
        private UIRootView _root;
        private UIService _ui;
        private UIScreenScope _screens;

        [SetUp]
        public void SetUp()
        {
            _root = Object.Instantiate(AssetDatabase.LoadAssetAtPath<UIRootView>(RootPath));
            var container = new DiContainer();
            container.BindInstance(_root);
            container.Bind<UIScreenFactory>().AsSingle();
            container.BindInterfacesAndSelfTo<UIService>().AsSingle();
            container.Bind<UIScreenScope>().AsSingle();
            _ui = container.Resolve<UIService>();
            _screens = container.Resolve<UIScreenScope>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root.gameObject);
            foreach (GameObject prefab in _prefabs)
            {
                Object.DestroyImmediate(prefab);
            }

            _prefabs.Clear();
        }

        [Test]
        public void Root_PrefabIsValid()
        {
            Assert.DoesNotThrow(_root.Validate);
        }

        [Test]
        public void Root_WithoutRaycaster_IsRejected()
        {
            Object.DestroyImmediate(_root.GetComponent<GraphicRaycaster>());

            Assert.Throws<InvalidOperationException>(_root.Validate);
        }

        [Test]
        public void ModalWindows_OnlyTopReceivesInput()
        {
            CanvasGroup first = OpenWindow<FirstWindow>(true);
            CanvasGroup second = OpenWindow<SecondWindow>(true);

            AssertInteraction(first, false);
            AssertInteraction(second, true);

            _ui.Close<SecondWindow>();
            AssertInteraction(first, true);
        }

        [Test]
        public void NonModalWindows_AllReceiveInput()
        {
            CanvasGroup first = OpenWindow<FirstWindow>(false);
            CanvasGroup second = OpenWindow<SecondWindow>(false);

            AssertInteraction(first, true);
            AssertInteraction(second, true);
        }

        [Test]
        public void ModalWindow_BlocksEverythingBelowUntilClosed()
        {
            CanvasGroup hud = OpenHud<FirstHud>(true);
            CanvasGroup first = OpenWindow<FirstWindow>(false);
            CanvasGroup second = OpenWindow<SecondWindow>(false);
            CanvasGroup modal = OpenWindow<ThirdWindow>(true);

            AssertInteraction(hud, false);
            AssertInteraction(first, false);
            AssertInteraction(second, false);
            AssertInteraction(modal, true);

            _ui.Close<ThirdWindow>();
            AssertInteraction(hud, true);
            AssertInteraction(first, true);
            AssertInteraction(second, true);
        }

        [Test]
        public void NonModalWindowAboveModal_KeepsModalInteractive()
        {
            CanvasGroup below = OpenWindow<FirstWindow>(false);
            CanvasGroup modal = OpenWindow<SecondWindow>(true);
            CanvasGroup above = OpenWindow<ThirdWindow>(false);

            AssertInteraction(below, false);
            AssertInteraction(modal, true);
            AssertInteraction(above, true);
        }

        [Test]
        public void Hud_IsPassiveByDefault()
        {
            CanvasGroup hud = OpenHud<FirstHud>(false);

            AssertInteraction(hud, false);
            Assert.IsFalse(hud.GetComponentInChildren<Image>(true).raycastTarget);
        }

        [Test]
        public void InteractiveHud_ReceivesInputBesideNonModalWindow()
        {
            CanvasGroup interactive = OpenHud<FirstHud>(true);
            CanvasGroup passive = OpenHud<SecondHud>(false);
            OpenWindow<FirstWindow>(false);

            AssertInteraction(interactive, true);
            AssertInteraction(passive, false);
            Assert.IsTrue(interactive.GetComponentInChildren<Image>(true).raycastTarget);
        }

        [Test]
        public void InteractiveHud_OpenedUnderModal_StaysBlocked()
        {
            OpenWindow<FirstWindow>(true);

            AssertInteraction(OpenHud<FirstHud>(true), false);
        }

        [Test]
        public void OverlappingScreens_ShareRootRaycaster()
        {
            var root = _root.GetComponent<GraphicRaycaster>();
            var hud = OpenHud<FirstHud>(true).GetComponent<GraphicRaycaster>();
            var window = OpenWindow<FirstWindow>(false).GetComponent<GraphicRaycaster>();

            Assert.AreSame(root, hud.rootRaycaster);
            Assert.AreSame(root, window.rootRaycaster);
        }

        [Test]
        public void Cancel_GoesToTopWindowOnly()
        {
            OpenWindow<FirstWindow>(false);
            OpenWindow<SecondWindow>(false);

            CancelTop();
            Assert.IsTrue(_ui.IsOpen<FirstWindow>());
            Assert.IsFalse(_ui.IsOpen<SecondWindow>());
        }

        [Test]
        public void Selection_InLowerWindow_IsRestoredWhenItBecomesTop()
        {
            CanvasGroup first = OpenWindow<FirstWindow>(false);
            OpenWindow<SecondWindow>(false);
            GameObject button = first.GetComponentInChildren<Button>().gameObject;
            _root.EventSystem.SetSelectedGameObject(button);

            _ui.Close<SecondWindow>();

            Assert.AreSame(button, _root.EventSystem.currentSelectedGameObject);
        }

        [Test]
        public void InteractiveHud_WithoutRaycaster_IsRejected()
        {
            TestHudView view = CreateHud(true);
            Object.DestroyImmediate(view.GetComponent<GraphicRaycaster>());

            Assert.Throws<InvalidOperationException>(view.Validate);
        }

        [Test]
        public void Background_IsRequiredOnlyForModalWindows()
        {
            Assert.Throws<InvalidOperationException>(CreateWindow(true, false).Validate);
            Assert.DoesNotThrow(CreateWindow(false, false).Validate);
        }

        private static void AssertInteraction(CanvasGroup group, bool expected)
        {
            Assert.AreEqual(expected, group.interactable);
            Assert.AreEqual(expected, group.blocksRaycasts);
        }

        private void CancelTop()
        {
            typeof(UIService).GetMethod("HandleCancel", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(_ui, null);
        }

        private CanvasGroup OpenWindow<TController>(bool isModal) where TController : TestWindow
        {
            _screens.RegisterWindow<TestModel, TestWindowView, TController>(CreateWindow(isModal, isModal));
            return _ui.Open<TController>().Group;
        }

        private CanvasGroup OpenHud<TController>(bool isInteractive) where TController : TestHud
        {
            _screens.RegisterHud<TestModel, TestHudView, TController>(CreateHud(isInteractive));
            return _ui.Open<TController>().Group;
        }

        private TestWindowView CreateWindow(bool isModal, bool hasBackground)
        {
            TestWindowView view = CreateView<TestWindowView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_isModal").boolValue = isModal;
            if (hasBackground)
            {
                Image background = CreateChild<Image>(view.transform, "Background");
                background.rectTransform.anchorMin = Vector2.zero;
                background.rectTransform.anchorMax = Vector2.one;
                background.rectTransform.sizeDelta = Vector2.zero;
                serialized.FindProperty("_background").objectReferenceValue = background;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            CreateChild<Image>(view.transform, "Button").gameObject.AddComponent<Button>();
            return view;
        }

        private TestHudView CreateHud(bool isInteractive)
        {
            TestHudView view = CreateView<TestHudView>();
            view.gameObject.AddComponent<GraphicRaycaster>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_isInteractive").boolValue = isInteractive;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            CreateChild<Image>(view.transform, "Button").gameObject.AddComponent<Button>();
            return view;
        }

        private T CreateView<T>() where T : UIScreenView
        {
            var prefab = new GameObject(typeof(T).Name, typeof(RectTransform));
            prefab.SetActive(false);
            _prefabs.Add(prefab);
            return prefab.AddComponent<T>();
        }

        private static T CreateChild<T>(Transform parent, string name) where T : Component
        {
            var child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent, false);
            return child.AddComponent<T>();
        }

        private sealed class TestModel : IUIScreenModel
        {
            public void Reset()
            {
            }
        }

        private abstract class TestWindow : UIWindowController
        {
            protected TestWindow(TestModel model, TestWindowView view) : base(model, view)
            {
                Group = view.GetComponent<CanvasGroup>();
            }

            public CanvasGroup Group { get; }

            public override void HandleCancel() => RequestClose();
        }

        private abstract class TestHud : UIHudController
        {
            protected TestHud(TestModel model, TestHudView view) : base(model, view)
            {
                Group = view.GetComponent<CanvasGroup>();
            }

            public CanvasGroup Group { get; }
        }

        private sealed class FirstWindow : TestWindow
        {
            public FirstWindow(TestModel model, TestWindowView view) : base(model, view) { }
        }

        private sealed class SecondWindow : TestWindow
        {
            public SecondWindow(TestModel model, TestWindowView view) : base(model, view) { }
        }

        private sealed class ThirdWindow : TestWindow
        {
            public ThirdWindow(TestModel model, TestWindowView view) : base(model, view) { }
        }

        private sealed class FirstHud : TestHud
        {
            public FirstHud(TestModel model, TestHudView view) : base(model, view) { }
        }

        private sealed class SecondHud : TestHud
        {
            public SecondHud(TestModel model, TestHudView view) : base(model, view) { }
        }
    }
}
