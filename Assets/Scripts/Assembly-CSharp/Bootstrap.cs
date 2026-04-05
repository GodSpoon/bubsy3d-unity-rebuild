using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Creates minimal placeholder objects needed by the game code to run.
/// This allows the game to function while waiting for real asset extraction.
/// </summary>
public class Bootstrap
{
    [RuntimeInitializeOnLoadMethod]
    static void OnLoad()
    {
        CreateCamera();
        CreateLighting();
        CreateGround();
        CreatePlayer();
        CreateAmbience();
        CreateUI();
        Debug.Log("[Bootstrap] Placeholder scene initialized");
    }

    static void CreateCamera()
    {
        var cam = GameObject.Find("Main Camera");
        if (!cam)
        {
            cam = new GameObject("Main Camera");
            cam.AddComponent<Camera>();
            cam.tag = "MainCamera";
        }
        cam.transform.position = new Vector3(0, 5, -10);
        cam.transform.LookAt(Vector3.zero);
    }

    static void CreateLighting()
    {
        if (!GameObject.Find("Directional Light"))
        {
            var light = new GameObject("Directional Light");
            light.AddComponent<Light>().type = LightType.Directional;
        }
    }

    static void CreateGround()
    {
        if (!GameObject.Find("Ground"))
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(10, 1, 10);
            var shader = Shader.Find("Standard");
            if (shader != null)
            {
                ground.GetComponent<Renderer>().material = new Material(shader);
            }
        }
    }

    static void CreatePlayer()
    {
        if (!GameObject.Find("bubsy"))
        {
            var bubsy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            bubsy.name = "bubsy";
            bubsy.tag = "Player";
            bubsy.transform.position = new Vector3(0, 1, 0);
            // Remove the default CapsuleCollider since CharacterController replaces it
            Object.Destroy(bubsy.GetComponent<CapsuleCollider>());
            var cc = bubsy.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.center = new Vector3(0, 1, 0);
            var pm = bubsy.AddComponent<PlayerMove>();
            pm.rotationSpeed = 100f;
            pm.movementSpeed = 5f;
            var animObj = new GameObject("myAnimation");
            animObj.transform.parent = bubsy.transform;
            animObj.transform.localPosition = Vector3.zero;
            var pCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pCube.name = "pCube1";
            pCube.transform.parent = animObj.transform;
            pCube.transform.localPosition = Vector3.zero;
            pCube.transform.localScale = Vector3.one * 0.5f;
        }
    }

    static void CreateAmbience()
    {
        if (!GameObject.Find("Ambience"))
        {
            var amb = new GameObject("Ambience");
            amb.AddComponent<AudioSource>();
        }
    }

    static void CreateUI()
    {
        var canvas = GameObject.Find("Canvas");
        if (!canvas)
        {
            canvas = new GameObject("Canvas");
            canvas.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.AddComponent<CanvasScaler>();
            canvas.AddComponent<GraphicRaycaster>();
        }

        if (!GameObject.Find("Chapter_text"))
        {
            var chapterObj = new GameObject("Chapter_text");
            chapterObj.transform.parent = canvas.transform;
            var text = chapterObj.AddComponent<Text>();
            text.text = "Chapter 1";
            text.fontSize = 24;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            chapterObj.transform.localPosition = new Vector3(0, 100, 0);
        }

        if (!GameObject.Find("Title_text"))
        {
            var titleObj = new GameObject("Title_text");
            titleObj.transform.parent = canvas.transform;
            var text = titleObj.AddComponent<Text>();
            text.text = "Bubsy Land";
            text.fontSize = 48;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.yellow;
            titleObj.transform.localPosition = new Vector3(0, 50, 0);
        }
    }
}
