using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileGenerator : MonoBehaviour {
	private float trackLength;
	public GameObject[] track;
	public Transform player;
	public float generateDistance;
	private List <GameObject> allTracks;
	private int i;
	private Mesh collectibleMesh;
	private Material[] collectibleMaterials;
	private Vector3 collectibleScale = Vector3.one;

	void Start () {
		i = 0;
		allTracks = new List<GameObject>();
		trackLength = 0f;
		CacheCollectibleTemplate();
		trackGenerator ();
		trackGenerator ();
		trackGenerator ();
		trackGenerator ();
		trackGenerator ();
	}

	void Update () {
		if ((trackLength - player.position.z) <= generateDistance) {
			trackGenerator ();
			deleteTrack();
		}
	}

	void trackGenerator(){
		GameObject obj;
		if (i < 3) {
			obj = track [0];
			i++;
		}else
			obj = track [Random.Range (1, track.Length)];
		GameObject newTrack = Instantiate (obj,new Vector3(0,0,trackLength),obj.transform.rotation);
		ApplyDiamondLookToLoopCollectibles(newTrack);
		allTracks.Add (newTrack);
		trackLength += 30f;
	}

	void CacheCollectibleTemplate(){
		GameObject template = GameObject.Find("Diamond");
		if (template == null) {
			template = GameObject.Find("Coin");
		}
		if (template == null) {
			return;
		}

		MeshFilter meshFilter = template.GetComponent<MeshFilter>();
		MeshRenderer meshRenderer = template.GetComponent<MeshRenderer>();
		if (meshFilter != null) {
			collectibleMesh = meshFilter.sharedMesh;
			collectibleScale = template.transform.localScale;
		}
		if (meshRenderer != null) {
			collectibleMaterials = meshRenderer.sharedMaterials;
		}
	}

	void ApplyDiamondLookToLoopCollectibles(GameObject trackRoot){
		Transform[] children = trackRoot.GetComponentsInChildren<Transform>(true);
		foreach (Transform child in children) {
			if (!child.name.ToLower().Contains("coin")) {
				continue;
			}

			MeshFilter meshFilter = child.GetComponent<MeshFilter>();
			if (meshFilter != null && collectibleMesh != null) {
				meshFilter.sharedMesh = collectibleMesh;
			}

			MeshRenderer meshRenderer = child.GetComponent<MeshRenderer>();
			if (meshRenderer != null && collectibleMaterials != null && collectibleMaterials.Length > 0) {
				meshRenderer.sharedMaterials = collectibleMaterials;
			}

			child.localScale = collectibleScale;
			child.gameObject.SetActive(true);
		}
	}

	void deleteTrack(){
		Destroy (allTracks[0]);
		allTracks.RemoveAt (0);
	}
}
