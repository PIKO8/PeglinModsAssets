using ProfileMod.Scripts;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Editor
{
  public class SceneCleaner : IProcessSceneWithReport
  {
    public int callbackOrder => 0;
    public void OnProcessScene(Scene scene, BuildReport report)
    {
      // Если отчета нет (Play Mode), выходим
      if (report == null) return;

      // Проверяем, что в названии отчета есть упоминание AssetBundles
      // В вашем логе это "Build AssetBundles"
      bool isAssetBundleBuild = report.name.Contains("AssetBundles");

      if (!isAssetBundleBuild)
      {
        return;
      }

      // Ваша логика очистки
      Debug.Log($"Очистка сцены {scene.name} специально для AssetBundle...");

      // Ищем все наши метки
      var objectsToCleanup = Object.FindObjectsOfType<EditorOnlyGameObject>();
      foreach (var tag in objectsToCleanup) 
      {
        // Удаляем весь объект, на котором висит метка
        Object.DestroyImmediate(tag.gameObject);
      }
      var componentsToCleanup = Object.FindObjectsOfType<EditorOnlyBehaviour>();
      foreach (var tag in componentsToCleanup)
      {
        // Удаляем весь компонент, на который висит метка
        if (tag.objects != null && tag.objects.Length > 0)
        {
          foreach (var tagObject in tag.objects)
          {
            Object.DestroyImmediate(tagObject);
          }
        }
        Object.DestroyImmediate(tag);
      }
    }
  }
}
