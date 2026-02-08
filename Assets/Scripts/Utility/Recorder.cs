using UnityEngine;

#if UNITY_EDITOR
using UnityEditor.Recorder;
using UnityEditor.Recorder.Input;
using UnityEditor;
#endif

public class AutoRecorder : MonoBehaviour {
#if UNITY_EDITOR
    private RecorderController m_RecorderController;
    private GameObject m_SpectatorCameraObj;
    private RenderTexture m_RenderTexture; // Ovde cemo cuvati sliku
#endif

    void Start() {
#if UNITY_EDITOR
        // 1. KREIRANJE RENDER TEXTURE (Virtuelni ekran)
        // Pravimo sliku 1920x1080 u memoriji
        m_RenderTexture = new RenderTexture(1920, 1080, 24);
        m_RenderTexture.name = "VR_Recording_Texture";

        // 2. KREIRANJE "SPECTATOR" KAMERE
        if (Camera.main != null) {
            m_SpectatorCameraObj = new GameObject("VR_Spectator_Camera");
            Camera spectatorCam = m_SpectatorCameraObj.AddComponent<Camera>();

            // Kopiramo podesavanja sa VR kamere
            spectatorCam.CopyFrom(Camera.main);

            // Kacimo na glavu i resetujemo poziciju na 0,0,0 (SREDINA GLAVE)
            m_SpectatorCameraObj.transform.SetParent(Camera.main.transform);
            m_SpectatorCameraObj.transform.localPosition = Vector3.zero;
            m_SpectatorCameraObj.transform.localRotation = Quaternion.identity;

            // ISKLJUCUJEMO VR ZA OVU KAMERU
            spectatorCam.stereoTargetEye = StereoTargetEyeMask.None;

            // *** KLJUCNO: ***
            // Kazemo kameri da ne salje sliku na ekran, nego u nasu Teksturu
            spectatorCam.targetTexture = m_RenderTexture;

            Debug.Log("Spectator kamera i Render Texture kreirani.");
        }
        else {
            Debug.LogError("Nema MainCamera! Snimanje nece raditi kako treba.");
            return;
        }

        // 3. PODESAVANJE SNIMACA
        var controllerSettings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
        m_RecorderController = new RecorderController(controllerSettings);

        var videoRecorder = ScriptableObject.CreateInstance<MovieRecorderSettings>();
        videoRecorder.name = "VR Auto Recorder";
        videoRecorder.Enabled = true;
        videoRecorder.OutputFormat = MovieRecorderSettings.VideoRecorderOutputFormat.MP4;
        videoRecorder.VideoBitRateMode = UnityEditor.VideoBitrateMode.High;
        videoRecorder.OutputFile = "Recordings/VR_Gameplay_<Take>";

        // *** KLJUCNA PROMENA ***
        // Umesto GameViewInputSettings, koristimo RenderTextureInputSettings
        var textureSettings = new RenderTextureInputSettings();
        textureSettings.RenderTexture = m_RenderTexture; // Ubacujemo nasu teksturu

        videoRecorder.ImageInputSettings = textureSettings;

        controllerSettings.AddRecorderSettings(videoRecorder);
        controllerSettings.SetRecordModeToManual();
        controllerSettings.FrameRate = 60.0f;

        m_RecorderController.PrepareRecording();
        m_RecorderController.StartRecording();

        Debug.Log("VR SNIMANJE POCELO (Preko Render Texture).");
#endif
    }

    void OnApplicationQuit() {
#if UNITY_EDITOR
        if (m_RecorderController != null && m_RecorderController.IsRecording()) {
            m_RecorderController.StopRecording();
            Debug.Log("SNIMANJE ZAVRSENO.");
        }

        // Ciscenje memorije
        if (m_SpectatorCameraObj != null) {
            DestroyImmediate(m_SpectatorCameraObj);
        }
        if (m_RenderTexture != null) {
            m_RenderTexture.Release();
            DestroyImmediate(m_RenderTexture);
        }
#endif
    }
}