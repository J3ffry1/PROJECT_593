using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Arranque593
{
    // Punto de entrada para Unity -batchmode -executeMethod Arranque593.Ejecutar
    public static void Ejecutar()
    {
        if (!Application.isBatchMode)
            throw new InvalidOperationException("Usar en modo batch. Para el editor interactivo usa el menu Project 593.");
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new InvalidOperationException("Iniciar Unity con -buildTarget Android.");
        Compilar593.Verificar();
        const string escena = "Assets/Project593/LaCuadra.unity";
        if (File.Exists(escena))
            EditorSceneManager.OpenScene(escena, OpenSceneMode.Single);
        else
            Crear593.Crear();
        var activa = SceneManager.GetActiveScene();
        if (!activa.IsValid() || activa.isDirty || string.IsNullOrEmpty(activa.path))
            throw new InvalidOperationException("No se pudo preparar una escena guardada.");
        Debug.Log("PROJECT 593 escena " + activa.path);
        Partida593.VerificarLAN();
        Compilar593.Android();
    }
}

