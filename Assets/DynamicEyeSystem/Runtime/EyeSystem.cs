using UnityEngine;

public class EyeSystem : MonoBehaviour
{
    [Header("Setup")]
    public Transform eyeAnchor;

    [Header("Config")]
    public EyeConfig config;

    [ContextMenu("Build Eyes")]
    public void BuildEyes()
    {
        if (eyeAnchor == null)
        {
            Debug.LogError("Eye Anchor is missing.");
            return;
        }

        if (config == null)
        {
            Debug.LogError("Eye Config is missing.");
            return;
        }

        ClearExisting();

        GameObject root =
            new GameObject("EyeSystemRoot");

        root.transform.SetParent(transform);

        root.transform.position =
            eyeAnchor.position;

        root.transform.rotation =
            eyeAnchor.rotation;

        CreateEye(
            "LeftEye",
            root.transform,
            -config.eyeSpacing);

        CreateEye(
            "RightEye",
            root.transform,
            config.eyeSpacing);
    }

    private void CreateEye(
        string eyeName,
        Transform parent,
        float xOffset)
    {
        GameObject eye =
            new GameObject(eyeName);

        eye.transform.SetParent(parent);

        eye.transform.localPosition =
            new Vector3(xOffset, 0f, 0f);

        eye.transform.localRotation =
            Quaternion.identity;

        eye.transform.localScale =
            Vector3.one * config.eyeScale;

        CreateLayer(
            "Background",
            config.backgroundTexture,
            eye.transform,
            0f);

        CreateLayer(
            "Pupil",
            config.pupilTexture,
            eye.transform,
            -config.layerDepth);

        CreateLayer(
            "Outline",
            config.outlineTexture,
            eye.transform,
            -config.layerDepth * 2f);

        EyeController controller =
            eye.AddComponent<EyeController>();

        controller.Initialize(config);
    }

    private Transform CreateLayer(
        string layerName,
        Texture2D texture,
        Transform parent,
        float zOffset)
    {
        GameObject quad =
            GameObject.CreatePrimitive(
                PrimitiveType.Quad);

        quad.name = layerName;

        quad.transform.SetParent(parent);

        quad.transform.localPosition =
            new Vector3(0f, 0f, zOffset);

        quad.transform.localRotation =
            Quaternion.identity;

        quad.transform.localScale =
            Vector3.one;

        Collider collider =
            quad.GetComponent<Collider>();

        if (collider != null)
        {
            DestroyImmediate(collider);
        }

        Material material =
            new Material(
                Shader.Find("Unlit/Transparent"));

        material.mainTexture = texture;

        MeshRenderer renderer =
            quad.GetComponent<MeshRenderer>();

        renderer.material = material;

        return quad.transform;
    }

    private void ClearExisting()
    {
        Transform existing =
            transform.Find("EyeSystemRoot");

        if (existing != null)
        {
            DestroyImmediate(existing.gameObject);
        }
    }
}