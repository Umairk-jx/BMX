using System.Collections.Generic;
using BMX.Gameplay.Levels;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace BMX.Tests
{
    public sealed class ThemeApplierTests
    {
        private readonly List<Object> _created = new List<Object>();
        private GameObject _environment;
        private Material _original;
        private Material _terrain;
        private Material _rocks;

        [SetUp]
        public void SetUp()
        {
            _environment = Track(new GameObject("Environment"));
            _original = NewMaterial("Original");
            _terrain = NewMaterial("ThemeTerrain");
            _rocks = NewMaterial("ThemeRocks");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (Object created in _created) Object.DestroyImmediate(created);
            _created.Clear();
        }

        [Test]
        public void Apply_TaggedRenderer_UsesThemeSharedMaterial()
        {
            Renderer rock = Tagged("Rock", ThemeMaterialSlot.Rocks, -1, 1);
            int changed = ThemeApplier.Apply(_environment, Theme());

            Assert.AreEqual(1, changed);
            Assert.AreSame(_rocks, rock.sharedMaterial, "Must be the theme asset itself, not an instance.");
        }

        [Test]
        public void Apply_EmptySlot_KeepsPrefabMaterial()
        {
            Renderer prop = Tagged("Prop", ThemeMaterialSlot.Props, -1, 1);
            Assert.AreEqual(0, ThemeApplier.Apply(_environment, Theme()));
            Assert.AreSame(_original, prop.sharedMaterial);
        }

        [Test]
        public void Apply_MaterialIndex_SwapsOnlyThatSubmesh()
        {
            Renderer ground = Tagged("Ground", ThemeMaterialSlot.Terrain, 1, 2);
            ThemeApplier.Apply(_environment, Theme());

            Assert.AreSame(_original, ground.sharedMaterials[0]);
            Assert.AreSame(_terrain, ground.sharedMaterials[1]);
        }

        [Test]
        public void Apply_AllIndices_SwapsEverySubmesh()
        {
            Renderer ground = Tagged("Ground", ThemeMaterialSlot.Terrain, -1, 3);
            ThemeApplier.Apply(_environment, Theme());

            foreach (Material material in ground.sharedMaterials) Assert.AreSame(_terrain, material);
        }

        [Test]
        public void Apply_UntaggedRenderer_Untouched()
        {
            Renderer plain = NewRenderer("Plain", 1);
            ThemeApplier.Apply(_environment, Theme());
            Assert.AreSame(_original, plain.sharedMaterial);
        }

        [Test]
        public void Apply_InactiveChild_IsThemed()
        {
            Renderer rock = Tagged("Rock", ThemeMaterialSlot.Rocks, -1, 1);
            rock.gameObject.SetActive(false);
            ThemeApplier.Apply(_environment, Theme());
            Assert.AreSame(_rocks, rock.sharedMaterial);
        }

        [Test]
        public void Apply_IndexOutOfRange_WarnsAndKeepsMaterials()
        {
            Renderer rock = Tagged("Rock", ThemeMaterialSlot.Rocks, 4, 1);
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("has no material 4"));

            Assert.AreEqual(0, ThemeApplier.Apply(_environment, Theme()));
            Assert.AreSame(_original, rock.sharedMaterial);
        }

        [Test]
        public void Apply_NullThemeOrRoot_ChangesNothing()
        {
            Renderer rock = Tagged("Rock", ThemeMaterialSlot.Rocks, -1, 1);
            Assert.AreEqual(0, ThemeApplier.Apply(_environment, null));
            Assert.AreEqual(0, ThemeApplier.Apply(null, Theme()));
            Assert.AreSame(_original, rock.sharedMaterial);
        }

        [Test]
        public void GetMaterial_ReturnsSlotMaterials()
        {
            ThemeDefinition theme = Theme();
            Assert.AreSame(_terrain, theme.GetMaterial(ThemeMaterialSlot.Terrain));
            Assert.AreSame(_rocks, theme.GetMaterial(ThemeMaterialSlot.Rocks));
            Assert.IsNull(theme.GetMaterial(ThemeMaterialSlot.Props));
        }

        private ThemeDefinition Theme()
        {
            var theme = Track(ScriptableObject.CreateInstance<ThemeDefinition>());
            var serialized = new SerializedObject(theme);
            serialized.FindProperty("_terrainMaterial").objectReferenceValue = _terrain;
            serialized.FindProperty("_rocksMaterial").objectReferenceValue = _rocks;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return theme;
        }

        private Renderer Tagged(string name, ThemeMaterialSlot slot, int index, int materialCount)
        {
            Renderer renderer = NewRenderer(name, materialCount);
            renderer.gameObject.AddComponent<ThemeMaterialTag>().Configure(slot, index);
            return renderer;
        }

        private Renderer NewRenderer(string name, int materialCount)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_environment.transform, false);
            var renderer = go.AddComponent<MeshRenderer>();
            var materials = new Material[materialCount];
            for (int i = 0; i < materialCount; i++) materials[i] = _original;
            renderer.sharedMaterials = materials;
            return renderer;
        }

        private Material NewMaterial(string name) => Track(new Material(Shader.Find("Hidden/InternalErrorShader")) { name = name });

        private T Track<T>(T created) where T : Object
        {
            _created.Add(created);
            return created;
        }
    }
}
