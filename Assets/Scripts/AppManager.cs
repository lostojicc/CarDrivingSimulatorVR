using UnityEngine;

public class AppManager : PersistentSingleton<AppManager> {
	public void Exit() {
		Application.Quit();
		#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
		#endif
	}
}
