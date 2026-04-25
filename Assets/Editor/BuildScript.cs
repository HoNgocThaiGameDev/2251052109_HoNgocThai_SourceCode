using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
using System.Linq;

public class BuildScript
{
    private static readonly string BUILD_OUTPUT_PATH = "Builds/Android/HyperGunner.aab";
    
    [MenuItem("Build/Build Android AAB (Jenkins)")]
    public static void BuildAndroid()
    {
        Debug.Log("=== Starting Android Build ===");
        
        // Lấy danh sách scenes đã enable
        string[] scenes = GetEnabledScenes();
        Debug.Log($"Building {scenes.Length} scenes");
        
        // Tạo thư mục Builds nếu chưa có
        string buildDir = Path.GetDirectoryName(BUILD_OUTPUT_PATH);
        if (!Directory.Exists(buildDir))
        {
            Directory.CreateDirectory(buildDir);
        }
        
        // Cấu hình build
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = BUILD_OUTPUT_PATH,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        
        // Cấu hình Android settings
        EditorUserBuildSettings.buildAppBundle = true;
        
        // Tự động tăng Bundle Version Code
        int currentVersionCode = PlayerSettings.Android.bundleVersionCode;
        PlayerSettings.Android.bundleVersionCode = currentVersionCode + 1;
        Debug.Log($"Version Code: {currentVersionCode} -> {PlayerSettings.Android.bundleVersionCode}");
        
        // Cấu hình Keystore - Đọc từ Environment Variables (Jenkins Credentials)
        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = System.Environment.GetEnvironmentVariable("KEYSTORE_PATH") ?? "D:/keyStorage/user.keystore";
        PlayerSettings.Android.keystorePass = System.Environment.GetEnvironmentVariable("KEYSTORE_PASS") ?? "";
        PlayerSettings.Android.keyaliasName = System.Environment.GetEnvironmentVariable("KEY_ALIAS") ?? "hg";
        PlayerSettings.Android.keyaliasPass = System.Environment.GetEnvironmentVariable("KEY_PASS") ?? "";
        
        // Build
        Debug.Log("Starting build process...");
        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        
        // Kết quả
        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"=== BUILD SUCCEEDED ===");
            Debug.Log($"Output: {BUILD_OUTPUT_PATH}");
            Debug.Log($"Size: {summary.totalSize / 1024 / 1024} MB");
            Debug.Log($"Time: {summary.totalTime.TotalSeconds:F2} seconds");
            EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError($"=== BUILD FAILED ===");
            Debug.LogError($"Result: {summary.result}");
            Debug.LogError($"Errors: {summary.totalErrors}");
            Debug.LogError($"Warnings: {summary.totalWarnings}");
            
            // Log chi tiết lỗi
            foreach (var step in report.steps)
            {
                foreach (var message in step.messages)
                {
                    if (message.type == LogType.Error)
                    {
                        Debug.LogError($"[{step.name}] {message.content}");
                    }
                }
            }
            
            EditorApplication.Exit(1);
        }
    }
    
    private static string[] GetEnabledScenes()
    {
        return EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();
    }
}
