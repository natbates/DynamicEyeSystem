using UnityEngine;

[System.Serializable]
public class EyeConfig
{
    [Header("Textures")]
    public Texture2D backgroundTexture;
    public Texture2D pupilTexture;
    public Texture2D outlineTexture;

    [Header("Layout")]
    [Range(0f, 1f)]
    public float eyeSpacing = 0.12f;

    [Range(0f, 1f)]
    public float eyeScale = 0.15f;

    [Range(0f, 1f)]
    public float layerDepth = 0.001f;

    [Header("Movement")]
    [Range(0f, 1f)]
    public float followStrength = 0.05f;

    [Range(0f, 1f)]
    public float maxOffset = 0.03f;

    [Range(0f, 20f)]
    public float smoothSpeed = 8f;

    [Header("Blinking")]
    public bool enableBlinking = true;

    [Range(0.01f, 1f)]
    public float blinkDuration = 0.08f;

    [Range(0f, 20f)]
    public float blinkIntervalMin = 2f;

    [Range(0f, 20f)]
    public float blinkIntervalMax = 5f;
}