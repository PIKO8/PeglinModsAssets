using System;
using System.IO;
using UnityEditor;

public class CreateAssersBundle
{
    [MenuItem("Assets/Build AssetBundles")]
    static void BuildAllAssetBundles()
    {
        BuildAssetBundles("Assets/AssetBundles");
    }

    public static void BuildThunderstoreBundles()
    {
        var outputPath = Environment.GetEnvironmentVariable("PEGLIN_BUNDLE_OUTPUT");
        if (string.IsNullOrWhiteSpace(outputPath))
            throw new InvalidOperationException("PEGLIN_BUNDLE_OUTPUT must point to the bundle output directory.");

        BuildAssetBundles(outputPath);
    }

    private static void BuildAssetBundles(string outputPath)
    {
        Directory.CreateDirectory(outputPath);
        var manifest = BuildPipeline.BuildAssetBundles(
            outputPath, BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows64);
        if (manifest == null)
            throw new InvalidOperationException("Unity failed to build the asset bundles.");
    }
}
