using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class MysteryTrainBuilder : EditorWindow
{
    private enum Tab { Case, Suspects, Clues, Scene }

    private const string CaseAssetFolder = "Assets/CaseAssets";
    private const string SuspectsFolder = CaseAssetFolder + "/Suspects";
    private const string CluesFolder = CaseAssetFolder + "/Clues";

    private Tab tab = Tab.Case;
    private Vector2 scroll;

    private GameCaseConfig activeCase;

    private string newSuspectId = "suspect_id";
    private string newSuspectName = "New Suspect";
    private string newSuspectBio = string.Empty;
    private Sprite newSuspectPortrait;

    private string newClueId = "clue_id";
    private string newClueName = "New Clue";
    private string newClueDesc = string.Empty;
    private Sprite newClueImage;
    private bool newClueIsKey;

    private GameObject roomPrefab;
    private GameObject playerPrefab;

    private int bulkRoomCount = 10;
    private float roomSpacing = 22f;
    private float roomWidth = 18f;
    private bool bulkAutoConnect = true;

    private GameObject connectRoomA;
    private GameObject connectRoomB;

    [MenuItem("Mystery Train/Builder %#m")]
    public static void Open()
    {
        GetWindow<MysteryTrainBuilder>("Mystery Train Builder").Show();
    }

    private void OnEnable()
    {
        roomPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Room.prefab");
        playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Player.prefab");

        if (activeCase == null)
        {
            List<GameCaseConfig> existing = FindAllAssetsOfType<GameCaseConfig>();
            if (existing.Count == 1)
            {
                activeCase = existing[0];
            }
        }
    }

    private void OnGUI()
    {
        DrawHeader();
        DrawTabs();
        EditorGUILayout.Space(8);
        scroll = EditorGUILayout.BeginScrollView(scroll);
        switch (tab)
        {
            case Tab.Case: DrawCaseTab(); break;
            case Tab.Suspects: DrawSuspectsTab(); break;
            case Tab.Clues: DrawCluesTab(); break;
            case Tab.Scene: DrawSceneTab(); break;
        }
        EditorGUILayout.EndScrollView();
    }

    private void DrawHeader()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        GUILayout.Label("Mystery Train Builder", EditorStyles.boldLabel);
        GUILayout.FlexibleSpace();
        EditorGUILayout.EndHorizontal();
    }

    private void DrawTabs()
    {
        EditorGUILayout.BeginHorizontal();
        DrawTabButton("Case", Tab.Case);
        DrawTabButton("Suspects", Tab.Suspects);
        DrawTabButton("Clues", Tab.Clues);
        DrawTabButton("Scene", Tab.Scene);
        EditorGUILayout.EndHorizontal();
    }

    private void DrawTabButton(string label, Tab t)
    {
        Color old = GUI.backgroundColor;
        if (tab == t)
        {
            GUI.backgroundColor = new Color(0.45f, 0.7f, 1f);
        }
        if (GUILayout.Button(label, EditorStyles.toolbarButton))
        {
            tab = t;
        }
        GUI.backgroundColor = old;
    }

    // ===== Case tab =====

    private void DrawCaseTab()
    {
        EditorGUILayout.LabelField("Active Case", EditorStyles.boldLabel);
        activeCase = (GameCaseConfig)EditorGUILayout.ObjectField("Case Config", activeCase, typeof(GameCaseConfig), false);

        EditorGUILayout.Space();

        if (activeCase == null)
        {
            EditorGUILayout.HelpBox("Pick or create a case to start.", MessageType.Info);
            if (GUILayout.Button("Create New Case Config", GUILayout.Height(28)))
            {
                activeCase = CreateCase();
            }

            List<GameCaseConfig> all = FindAllAssetsOfType<GameCaseConfig>();
            if (all.Count > 0)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Existing Cases", EditorStyles.boldLabel);
                foreach (GameCaseConfig c in all)
                {
                    if (GUILayout.Button(c.name))
                    {
                        activeCase = c;
                    }
                }
            }
            return;
        }

        SerializedObject so = new SerializedObject(activeCase);
        so.Update();
        SerializedProperty suspects = so.FindProperty("suspects");
        SerializedProperty murderer = so.FindProperty("murdererSuspectId");
        SerializedProperty minClues = so.FindProperty("minimumCluesToAccuse");
        SerializedProperty keyClues = so.FindProperty("requiredKeyClues");

        EditorGUILayout.PropertyField(minClues);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Suspects in Case", EditorStyles.boldLabel);
        for (int i = 0; i < suspects.arraySize; i++)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.PropertyField(suspects.GetArrayElementAtIndex(i), GUIContent.none);
            if (GUILayout.Button("X", GUILayout.Width(24)))
            {
                suspects.DeleteArrayElementAtIndex(i);
                EditorGUILayout.EndHorizontal();
                break;
            }
            EditorGUILayout.EndHorizontal();
        }
        if (GUILayout.Button("+ Empty Slot"))
        {
            suspects.arraySize++;
            suspects.GetArrayElementAtIndex(suspects.arraySize - 1).objectReferenceValue = null;
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Murderer", EditorStyles.boldLabel);
        List<SuspectData> suspectsList = new List<SuspectData>();
        for (int i = 0; i < suspects.arraySize; i++)
        {
            SuspectData s = suspects.GetArrayElementAtIndex(i).objectReferenceValue as SuspectData;
            if (s != null) suspectsList.Add(s);
        }
        if (suspectsList.Count == 0)
        {
            EditorGUILayout.HelpBox("Add suspects to the case first.", MessageType.Warning);
        }
        else
        {
            int currentIdx = 0;
            string[] options = new string[suspectsList.Count];
            for (int i = 0; i < suspectsList.Count; i++)
            {
                options[i] = suspectsList[i].DisplayName + " (" + suspectsList[i].SuspectId + ")";
                if (suspectsList[i].SuspectId == murderer.stringValue) currentIdx = i;
            }
            int newIdx = EditorGUILayout.Popup("Murderer", currentIdx, options);
            murderer.stringValue = suspectsList[newIdx].SuspectId;
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Required Key Clues", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(keyClues, true);

        so.ApplyModifiedProperties();
    }

    // ===== Suspects tab =====

    private void DrawSuspectsTab()
    {
        EditorGUILayout.LabelField("New Suspect", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        newSuspectId = EditorGUILayout.TextField("ID", newSuspectId);
        newSuspectName = EditorGUILayout.TextField("Display Name", newSuspectName);
        EditorGUILayout.LabelField("Bio");
        newSuspectBio = EditorGUILayout.TextArea(newSuspectBio, GUILayout.MinHeight(60));
        newSuspectPortrait = (Sprite)EditorGUILayout.ObjectField("Portrait", newSuspectPortrait, typeof(Sprite), false);

        bool addToCase = activeCase != null;
        string buttonLabel = addToCase ? "Create + Add to Active Case" : "Create Suspect";
        if (GUILayout.Button(buttonLabel, GUILayout.Height(26)))
        {
            SuspectData created = CreateSuspect(newSuspectId, newSuspectName, newSuspectBio, newSuspectPortrait);
            if (created != null && addToCase)
            {
                AddSuspectToCase(created);
            }
            if (created != null)
            {
                ResetSuspectForm();
            }
        }
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("All Suspects in Project", EditorStyles.boldLabel);
        List<SuspectData> all = FindAllAssetsOfType<SuspectData>();
        if (all.Count == 0)
        {
            EditorGUILayout.HelpBox("None yet.", MessageType.None);
        }
        foreach (SuspectData s in all)
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            EditorGUILayout.LabelField(s.DisplayName + "  [" + s.SuspectId + "]");
            if (GUILayout.Button("Edit", GUILayout.Width(50)))
            {
                Selection.activeObject = s;
                EditorGUIUtility.PingObject(s);
            }
            if (GUILayout.Button("Place in Scene", GUILayout.Width(120)))
            {
                PlaceSuspectInScene(s);
            }
            if (activeCase != null)
            {
                if (GUILayout.Button("Add to Case", GUILayout.Width(95)))
                {
                    AddSuspectToCase(s);
                }
            }
            EditorGUILayout.EndHorizontal();
        }
    }

    private void ResetSuspectForm()
    {
        newSuspectId = "suspect_id";
        newSuspectName = "New Suspect";
        newSuspectBio = string.Empty;
        newSuspectPortrait = null;
    }

    // ===== Clues tab =====

    private void DrawCluesTab()
    {
        EditorGUILayout.LabelField("New Clue", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        newClueId = EditorGUILayout.TextField("ID", newClueId);
        newClueName = EditorGUILayout.TextField("Name", newClueName);
        EditorGUILayout.LabelField("Description");
        newClueDesc = EditorGUILayout.TextArea(newClueDesc, GUILayout.MinHeight(60));
        newClueImage = (Sprite)EditorGUILayout.ObjectField("Image", newClueImage, typeof(Sprite), false);
        newClueIsKey = EditorGUILayout.Toggle("Key Clue", newClueIsKey);

        if (GUILayout.Button("Create Clue", GUILayout.Height(26)))
        {
            ClueData created = CreateClue(newClueId, newClueName, newClueDesc, newClueImage, newClueIsKey);
            if (created != null && activeCase != null && newClueIsKey)
            {
                AddKeyClueToCase(created);
            }
            if (created != null)
            {
                ResetClueForm();
            }
        }
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("All Clues in Project", EditorStyles.boldLabel);
        List<ClueData> all = FindAllAssetsOfType<ClueData>();
        if (all.Count == 0)
        {
            EditorGUILayout.HelpBox("None yet.", MessageType.None);
        }
        foreach (ClueData c in all)
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            string label = c.ClueName + "  [" + c.ClueId + "]" + (c.IsKeyClue ? "  ★" : string.Empty);
            EditorGUILayout.LabelField(label);
            if (GUILayout.Button("Edit", GUILayout.Width(50)))
            {
                Selection.activeObject = c;
                EditorGUIUtility.PingObject(c);
            }
            if (GUILayout.Button("Place in Scene", GUILayout.Width(120)))
            {
                PlaceClueInScene(c);
            }
            EditorGUILayout.EndHorizontal();
        }
    }

    private void ResetClueForm()
    {
        newClueId = "clue_id";
        newClueName = "New Clue";
        newClueDesc = string.Empty;
        newClueImage = null;
        newClueIsKey = false;
    }

    // ===== Scene tab =====

    private void DrawSceneTab()
    {
        EditorGUILayout.LabelField("Quick Scene Setup", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        if (GUILayout.Button("Bootstrap Whole Scene (Player + Room + GameFlow)", GUILayout.Height(30)))
        {
            BootstrapScene();
        }
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Bulk Build Rooms", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        bulkRoomCount = EditorGUILayout.IntSlider("Count", bulkRoomCount, 1, 30);
        roomSpacing = EditorGUILayout.Slider("Spacing (units)", roomSpacing, 10f, 60f);
        roomWidth = EditorGUILayout.Slider("Room Width (door offset)", roomWidth, 6f, 40f);
        bulkAutoConnect = EditorGUILayout.Toggle("Auto-connect with doors", bulkAutoConnect);
        if (GUILayout.Button("Create " + bulkRoomCount + " Rooms in a Row", GUILayout.Height(28)))
        {
            BulkCreateRooms();
        }
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Connect Two Rooms", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        connectRoomA = (GameObject)EditorGUILayout.ObjectField("Room A", connectRoomA, typeof(GameObject), true);
        connectRoomB = (GameObject)EditorGUILayout.ObjectField("Room B", connectRoomB, typeof(GameObject), true);
        if (GUILayout.Button("Connect A ↔ B (bi-directional doors)", GUILayout.Height(26)))
        {
            if (connectRoomA == null || connectRoomB == null)
            {
                EditorUtility.DisplayDialog("Pick rooms", "Drag both Room A and Room B in first.", "OK");
            }
            else if (connectRoomA == connectRoomB)
            {
                EditorUtility.DisplayDialog("Same room", "Pick two different rooms.", "OK");
            }
            else
            {
                ConnectRooms(connectRoomA, connectRoomB);
            }
        }
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Spawn", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        if (GUILayout.Button("Spawn Player", GUILayout.Height(24))) SpawnPrefab(playerPrefab, "Player");
        if (GUILayout.Button("Spawn Room (auto-place to right)", GUILayout.Height(24))) SpawnRoomNextToLast();
        if (GUILayout.Button("Spawn Accusation Terminal", GUILayout.Height(24))) SpawnAccusationTerminal();
        if (GUILayout.Button("Spawn / Update GameFlowManager", GUILayout.Height(24))) SpawnGameFlowManager();
        if (GUILayout.Button("Add Door + Transition (under selected room)", GUILayout.Height(24))) AddTransitionToSelectedRoom();
        if (GUILayout.Button("Refresh Clue Visuals (sync sprites from ClueData)", GUILayout.Height(24))) RefreshAllClueVisuals();
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Rooms in Scene", EditorStyles.boldLabel);
        List<GameObject> rooms = FindAllRoomInstances();
        if (rooms.Count == 0)
        {
            EditorGUILayout.HelpBox("No rooms yet.", MessageType.None);
        }
        foreach (GameObject r in rooms)
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            EditorGUILayout.LabelField(r.name + "  @ " + r.transform.position.ToString("F1"));
            if (GUILayout.Button("Select", GUILayout.Width(60)))
            {
                Selection.activeGameObject = r;
                if (SceneView.lastActiveSceneView != null)
                {
                    SceneView.lastActiveSceneView.FrameSelected();
                }
            }
            if (GUILayout.Button("→A", GUILayout.Width(34))) connectRoomA = r;
            if (GUILayout.Button("→B", GUILayout.Width(34))) connectRoomB = r;
            if (GUILayout.Button("Add Door", GUILayout.Width(80)))
            {
                Selection.activeGameObject = r;
                AddTransitionToSelectedRoom();
            }
            EditorGUILayout.EndHorizontal();
        }
    }

    // ===== Asset creation =====

    private void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string leaf = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, leaf);
    }

    private SuspectData CreateSuspect(string id, string name, string bio, Sprite portrait)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name))
        {
            EditorUtility.DisplayDialog("Missing fields", "Suspect needs both an ID and a name.", "OK");
            return null;
        }
        EnsureFolder(SuspectsFolder);
        SuspectData asset = ScriptableObject.CreateInstance<SuspectData>();
        SerializedObject so = new SerializedObject(asset);
        so.FindProperty("suspectId").stringValue = id;
        so.FindProperty("displayName").stringValue = name;
        so.FindProperty("bio").stringValue = bio;
        so.FindProperty("portrait").objectReferenceValue = portrait;
        so.ApplyModifiedProperties();
        string path = AssetDatabase.GenerateUniqueAssetPath(SuspectsFolder + "/" + id + ".asset");
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        EditorGUIUtility.PingObject(asset);
        return asset;
    }

    private ClueData CreateClue(string id, string name, string desc, Sprite img, bool isKey)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name))
        {
            EditorUtility.DisplayDialog("Missing fields", "Clue needs both an ID and a name.", "OK");
            return null;
        }
        EnsureFolder(CluesFolder);
        ClueData asset = ScriptableObject.CreateInstance<ClueData>();
        SerializedObject so = new SerializedObject(asset);
        so.FindProperty("clueId").stringValue = id;
        so.FindProperty("clueName").stringValue = name;
        so.FindProperty("description").stringValue = desc;
        so.FindProperty("clueImage").objectReferenceValue = img;
        so.FindProperty("isKeyClue").boolValue = isKey;
        so.ApplyModifiedProperties();
        string path = AssetDatabase.GenerateUniqueAssetPath(CluesFolder + "/" + id + ".asset");
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        EditorGUIUtility.PingObject(asset);
        return asset;
    }

    private GameCaseConfig CreateCase()
    {
        EnsureFolder(CaseAssetFolder);
        GameCaseConfig asset = ScriptableObject.CreateInstance<GameCaseConfig>();
        string path = AssetDatabase.GenerateUniqueAssetPath(CaseAssetFolder + "/GameCaseConfig.asset");
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        EditorGUIUtility.PingObject(asset);
        return asset;
    }

    private void AddSuspectToCase(SuspectData suspect)
    {
        if (activeCase == null || suspect == null) return;
        SerializedObject so = new SerializedObject(activeCase);
        SerializedProperty list = so.FindProperty("suspects");
        for (int i = 0; i < list.arraySize; i++)
        {
            if (list.GetArrayElementAtIndex(i).objectReferenceValue == suspect) return;
        }
        int idx = list.arraySize;
        list.arraySize++;
        list.GetArrayElementAtIndex(idx).objectReferenceValue = suspect;
        so.ApplyModifiedProperties();
    }

    private void AddKeyClueToCase(ClueData clue)
    {
        if (activeCase == null || clue == null) return;
        SerializedObject so = new SerializedObject(activeCase);
        SerializedProperty list = so.FindProperty("requiredKeyClues");
        for (int i = 0; i < list.arraySize; i++)
        {
            if (list.GetArrayElementAtIndex(i).objectReferenceValue == clue) return;
        }
        int idx = list.arraySize;
        list.arraySize++;
        list.GetArrayElementAtIndex(idx).objectReferenceValue = clue;
        so.ApplyModifiedProperties();
    }

    // ===== Scene operations =====

    private GameObject SpawnPrefab(GameObject prefab, string fallbackName)
    {
        if (prefab == null)
        {
            EditorUtility.DisplayDialog("Missing prefab", "Could not find " + fallbackName + ".prefab in Assets/", "OK");
            return null;
        }
        GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        Vector3 pos = SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView.pivot : Vector3.zero;
        pos.z = 0;
        inst.transform.position = pos;
        Undo.RegisterCreatedObjectUndo(inst, "Spawn " + fallbackName);
        Selection.activeGameObject = inst;
        EditorSceneManager.MarkSceneDirty(inst.scene);
        return inst;
    }

    private void SpawnRoomNextToLast()
    {
        if (roomPrefab == null)
        {
            EditorUtility.DisplayDialog("Missing prefab", "Could not find Room.prefab in Assets/", "OK");
            return;
        }
        List<GameObject> rooms = FindAllRoomInstances();
        Vector3 pos = Vector3.zero;
        if (rooms.Count > 0)
        {
            float maxX = float.NegativeInfinity;
            foreach (GameObject r in rooms) maxX = Mathf.Max(maxX, r.transform.position.x);
            pos = new Vector3(maxX + 25f, 0, 0);
        }
        GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(roomPrefab);
        inst.transform.position = pos;
        Undo.RegisterCreatedObjectUndo(inst, "Spawn Room");
        Selection.activeGameObject = inst;
        EditorSceneManager.MarkSceneDirty(inst.scene);
    }

    private List<GameObject> FindAllRoomInstances()
    {
        List<GameObject> result = new List<GameObject>();
        if (roomPrefab == null) return result;
        GameObject[] roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (GameObject root in roots)
        {
            if (PrefabUtility.GetCorrespondingObjectFromSource(root) == roomPrefab)
            {
                result.Add(root);
            }
        }
        return result;
    }

    private void SpawnAccusationTerminal()
    {
        GameObject go = new GameObject("AccusationTerminal");
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1.5f, 1.5f);
        go.AddComponent<AccusationTerminal>();
        Vector3 pos = SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView.pivot : Vector3.zero;
        pos.z = 0;
        go.transform.position = pos;
        Undo.RegisterCreatedObjectUndo(go, "Spawn AccusationTerminal");
        Selection.activeGameObject = go;
        EditorSceneManager.MarkSceneDirty(go.scene);
    }

    private void SpawnGameFlowManager()
    {
        GameFlowManager existing = FindFirstObjectByType<GameFlowManager>(FindObjectsInactive.Include);
        GameFlowManager gfm;
        if (existing != null)
        {
            gfm = existing;
            Selection.activeGameObject = gfm.gameObject;
        }
        else
        {
            GameObject go = new GameObject("GameFlowManager");
            gfm = go.AddComponent<GameFlowManager>();
            Undo.RegisterCreatedObjectUndo(go, "Spawn GameFlowManager");
            Selection.activeGameObject = go;
        }
        if (activeCase != null)
        {
            SerializedObject so = new SerializedObject(gfm);
            so.FindProperty("config").objectReferenceValue = activeCase;
            so.ApplyModifiedProperties();
        }
        EditorSceneManager.MarkSceneDirty(gfm.gameObject.scene);
    }

    private void BulkCreateRooms()
    {
        if (roomPrefab == null)
        {
            EditorUtility.DisplayDialog("Missing prefab", "Could not find Room.prefab in Assets/", "OK");
            return;
        }

        List<GameObject> existing = FindAllRoomInstances();
        GameObject rightmost = null;
        float startX = 0f;
        if (existing.Count > 0)
        {
            float maxX = float.NegativeInfinity;
            foreach (GameObject r in existing)
            {
                if (r.transform.position.x > maxX)
                {
                    maxX = r.transform.position.x;
                    rightmost = r;
                }
            }
            startX = maxX + roomSpacing;
        }

        List<GameObject> created = new List<GameObject>();
        for (int i = 0; i < bulkRoomCount; i++)
        {
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(roomPrefab);
            inst.name = "Room_" + (existing.Count + i + 1);
            inst.transform.position = new Vector3(startX + i * roomSpacing, 0f, 0f);
            Undo.RegisterCreatedObjectUndo(inst, "Bulk Spawn Room");
            created.Add(inst);
        }

        if (bulkAutoConnect)
        {
            GameObject prev = rightmost;
            foreach (GameObject room in created)
            {
                if (prev != null)
                {
                    ConnectRooms(prev, room);
                }
                prev = room;
            }
        }

        if (created.Count > 0)
        {
            Selection.activeGameObject = created[0];
        }
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    private void ConnectRooms(GameObject a, GameObject b)
    {
        Vector3 delta = b.transform.position - a.transform.position;
        if (delta.sqrMagnitude < 0.001f)
        {
            EditorUtility.DisplayDialog("Same position", "Rooms are at the same position — separate them first.", "OK");
            return;
        }

        Vector3 dir = Mathf.Abs(delta.x) >= Mathf.Abs(delta.y)
            ? new Vector3(Mathf.Sign(delta.x), 0f, 0f)
            : new Vector3(0f, Mathf.Sign(delta.y), 0f);

        float doorOffset = roomWidth * 0.5f - 1f;
        float destOffset = doorOffset - 3f;
        if (destOffset < 1f) destOffset = 1f;

        GameObject doorA = CreateDoor(a, dir * doorOffset, "DoorTo_" + b.name);
        GameObject destInB = CreateMarker(b, -dir * destOffset, "ArriveFrom_" + a.name);
        WireDestination(doorA, destInB.transform, b.transform);

        GameObject doorB = CreateDoor(b, -dir * doorOffset, "DoorTo_" + a.name);
        GameObject destInA = CreateMarker(a, dir * destOffset, "ArriveFrom_" + b.name);
        WireDestination(doorB, destInA.transform, a.transform);

        EditorSceneManager.MarkSceneDirty(a.scene);
    }

    private GameObject CreateDoor(GameObject parent, Vector3 localOffset, string name)
    {
        GameObject door = new GameObject(name);
        door.transform.SetParent(parent.transform);
        door.transform.localPosition = localOffset;
        BoxCollider2D col = door.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.5f, 3f);
        door.AddComponent<RoomTransition>();
        Undo.RegisterCreatedObjectUndo(door, "Connect: door");
        return door;
    }

    private GameObject CreateMarker(GameObject parent, Vector3 localOffset, string name)
    {
        GameObject marker = new GameObject(name);
        marker.transform.SetParent(parent.transform);
        marker.transform.localPosition = localOffset;
        Undo.RegisterCreatedObjectUndo(marker, "Connect: marker");
        return marker;
    }

    private void WireDestination(GameObject door, Transform destination, Transform roomCenter)
    {
        RoomTransition rt = door.GetComponent<RoomTransition>();
        SerializedObject so = new SerializedObject(rt);
        so.FindProperty("destinationPoint").objectReferenceValue = destination;
        SerializedProperty centerProp = so.FindProperty("roomCenterPoint");
        if (centerProp != null)
        {
            centerProp.objectReferenceValue = roomCenter;
        }
        so.ApplyModifiedProperties();
    }

    private void AddTransitionToSelectedRoom()
    {
        GameObject sel = Selection.activeGameObject;
        if (sel == null)
        {
            EditorUtility.DisplayDialog("Select a room", "Select a room GameObject in the Hierarchy first.", "OK");
            return;
        }

        GameObject door = new GameObject("Door");
        door.transform.SetParent(sel.transform);
        door.transform.localPosition = new Vector3(8f, 0f, 0f);
        BoxCollider2D col = door.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(2f, 4f);
        door.AddComponent<RoomTransition>();

        GameObject dest = new GameObject("DestinationPoint");
        dest.transform.SetParent(door.transform);
        dest.transform.localPosition = new Vector3(3f, 0f, 0f);

        Undo.RegisterCreatedObjectUndo(door, "Add Door");
        Selection.activeGameObject = door;
        EditorSceneManager.MarkSceneDirty(door.scene);
    }

    private void PlaceClueInScene(ClueData clue)
    {
        GameObject go = new GameObject("Clue_" + clue.ClueId);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        if (clue.ClueImage != null)
        {
            renderer.sprite = clue.ClueImage;
        }
        renderer.sortingOrder = 1;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = Vector2.one;
        col.isTrigger = true;

        ClueInteractable ci = go.AddComponent<ClueInteractable>();
        SerializedObject so = new SerializedObject(ci);
        so.FindProperty("clue").objectReferenceValue = clue;
        so.ApplyModifiedProperties();

        Vector3 pos = SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView.pivot : Vector3.zero;
        pos.z = 0;
        go.transform.position = pos;
        Undo.RegisterCreatedObjectUndo(go, "Place Clue");
        Selection.activeGameObject = go;
        EditorSceneManager.MarkSceneDirty(go.scene);
    }

    private void RefreshAllClueVisuals()
    {
        ClueInteractable[] all = FindObjectsByType<ClueInteractable>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int updated = 0;
        foreach (ClueInteractable ci in all)
        {
            ci.UpdateEditorVisual();
            updated++;
        }
        if (updated > 0)
        {
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }
        Debug.Log("Refreshed " + updated + " clue visual(s) in the scene.");
    }

    private void PlaceSuspectInScene(SuspectData suspect)
    {
        GameObject go = new GameObject("Suspect_" + suspect.SuspectId);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        if (suspect.Portrait != null)
        {
            renderer.sprite = suspect.Portrait;
        }
        renderer.sortingOrder = 1;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1.4f, 1.6f);

        SuspectInteractable si = go.AddComponent<SuspectInteractable>();
        SerializedObject so = new SerializedObject(si);
        so.FindProperty("suspect").objectReferenceValue = suspect;
        so.ApplyModifiedProperties();

        Vector3 pos = SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView.pivot : Vector3.zero;
        pos.z = 0;
        go.transform.position = pos;
        Undo.RegisterCreatedObjectUndo(go, "Place Suspect");
        Selection.activeGameObject = go;
        EditorSceneManager.MarkSceneDirty(go.scene);
    }

    private void BootstrapScene()
    {
        // Player
        if (FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include) == null && playerPrefab != null)
        {
            GameObject p = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            p.transform.position = Vector3.zero;
            Undo.RegisterCreatedObjectUndo(p, "Bootstrap Player");
        }
        // Room
        if (FindAllRoomInstances().Count == 0 && roomPrefab != null)
        {
            GameObject r = (GameObject)PrefabUtility.InstantiatePrefab(roomPrefab);
            r.transform.position = Vector3.zero;
            Undo.RegisterCreatedObjectUndo(r, "Bootstrap Room");
        }
        // GameFlow
        SpawnGameFlowManager();
        // AccusationTerminal
        if (FindFirstObjectByType<AccusationTerminal>(FindObjectsInactive.Include) == null)
        {
            SpawnAccusationTerminal();
        }
        // Camera
        if (Camera.main == null)
        {
            GameObject cam = new GameObject("Main Camera", typeof(Camera));
            cam.tag = "MainCamera";
            cam.transform.position = new Vector3(0, 0, -10);
            Camera c = cam.GetComponent<Camera>();
            c.orthographic = true;
            c.orthographicSize = 6f;
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = new Color(0.05f, 0.05f, 0.08f, 1f);
            Undo.RegisterCreatedObjectUndo(cam, "Bootstrap Camera");
        }
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    // ===== Utilities =====

    private List<T> FindAllAssetsOfType<T>() where T : Object
    {
        List<T> results = new List<T>();
        string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name);
        foreach (string g in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) results.Add(asset);
        }
        return results;
    }
}
