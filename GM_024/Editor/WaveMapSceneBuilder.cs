using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace OzReview.GM024
{
    public static class WaveMapSceneBuilder
    {
        const string Root = "Assets/GM_024";

        [MenuItem("Tools/GM 024/Create Wave Map")]
        public static void CreateWaveMap()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("Play 모드를 종료한 뒤 씬을 생성하세요.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
        }

        public static void Build()
        {
            if (NavMesh.GetSettingsCount() == 0)
            {
                throw new System.InvalidOperationException("Navigation에 기본 Agent 타입이 필요합니다.");
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            string folderGuid = AssetDatabase.CreateFolder(Root, "Generated");
            string folder = AssetDatabase.GUIDToAssetPath(folderGuid);
            if (string.IsNullOrEmpty(folder))
            {
                throw new System.InvalidOperationException("씬 저장 폴더를 만들 수 없습니다.");
            }

            Material floor = CreateMaterial(folder, "Floor", new Color(0.29f, 0.35f, 0.42f));
            Material wall = CreateMaterial(folder, "Wall", new Color(0.44f, 0.51f, 0.60f));
            Material obstacle = CreateMaterial(folder, "Obstacle", new Color(0.62f, 0.43f, 0.25f));
            Material doorMaterial = CreateMaterial(folder, "Door", new Color(0.96f, 0.67f, 0.15f));
            Material playerMaterial = CreateMaterial(folder, "Player", new Color(0.20f, 0.75f, 0.98f));
            Material enemyMaterial = CreateMaterial(folder, "Enemy", new Color(0.86f, 0.27f, 0.26f));

            Camera camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = 9f;
            camera.transform.rotation = Quaternion.Euler(60f, 0f, 0f);

            Light sun = new GameObject("Directional Light").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            sun.transform.rotation = Quaternion.Euler(55f, -30f, 0f);

            GameObject playerObject = new GameObject("Player");
            playerObject.transform.position = new Vector3(0f, 0.05f, -4.5f);
            camera.transform.position = playerObject.transform.position + new Vector3(0f, 17f, -10f);
            CharacterController controller = playerObject.AddComponent<CharacterController>();
            controller.center = Vector3.up;
            controller.height = 2f;
            controller.radius = 0.42f;
            WavePlayer player = playerObject.AddComponent<WavePlayer>();
            player.Configure(camera);

            GameObject playerVisual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerVisual.name = "Visual";
            playerVisual.transform.SetParent(playerObject.transform, false);
            playerVisual.transform.localPosition = Vector3.up;
            playerVisual.GetComponent<Renderer>().sharedMaterial = playerMaterial;
            Object.DestroyImmediate(playerVisual.GetComponent<Collider>());

            NavMeshBuildSettings agentSettings = NavMesh.GetSettingsByIndex(0);
            WaveEnemy enemyPrefab = CreateEnemyPrefab(folder, enemyMaterial, agentSettings.agentTypeID);

            RoomData[] data =
            {
                new RoomData { spawnCount = 1, health = 25, attack = 5, speed = 1.8f, size = 0.9f, agentRadius = 0.38f, agentHeight = 1.8f },
                new RoomData { spawnCount = 2, health = 45, attack = 8, speed = 2.3f, size = 1.1f, agentRadius = 0.46f, agentHeight = 2.2f },
                new RoomData { spawnCount = 3, health = 65, attack = 11, speed = 2.8f, size = 1.3f, agentRadius = 0.54f, agentHeight = 2.6f }
            };

            WaveRoom previousRoom = null;
            for (int i = 0; i < data.Length; i++)
            {
                Vector3 center = Vector3.forward * (i * 16f);
                GameObject roomObject = new GameObject("Room " + (i + 1));
                roomObject.transform.position = center;
                Transform geometry = new GameObject("Baked Geometry").transform;
                geometry.SetParent(roomObject.transform, false);

                BuildRoomGeometry(geometry, i, floor, wall, obstacle);

                GameObject door = null;
                if (i < data.Length - 1)
                {
                    door = Block("Exit Door", roomObject.transform, new Vector3(0f, 1.15f, 6f),
                        new Vector3(3f, 2.3f, 0.45f), doorMaterial);
                    Block("Corridor Floor", roomObject.transform, new Vector3(0f, -0.25f, 8f),
                        new Vector3(3f, 0.5f, 4.1f), floor);
                    Block("Corridor Left", roomObject.transform, new Vector3(-1.75f, 0.65f, 8f),
                        new Vector3(0.5f, 1.3f, 4f), wall);
                    Block("Corridor Right", roomObject.transform, new Vector3(1.75f, 0.65f, 8f),
                        new Vector3(0.5f, 1.3f, 4f), wall);
                }

                GameObject triggerObject = new GameObject("Room Entry Trigger");
                triggerObject.transform.SetParent(roomObject.transform, false);
                Rigidbody body = triggerObject.AddComponent<Rigidbody>();
                body.isKinematic = true;
                body.useGravity = false;

                BoxCollider trigger = triggerObject.AddComponent<BoxCollider>();
                trigger.isTrigger = true;
                trigger.center = new Vector3(0f, 1f, 0f);
                trigger.size = new Vector3(11f, 3f, 11f);

                Transform[] points = CreateSpawnPoints(roomObject.transform);
                NavMeshData mesh = BakeRoom(folder, geometry, points, agentSettings, i + 1);

                WaveRoom room = triggerObject.AddComponent<WaveRoom>();
                room.Configure(i + 1, data[i], player, enemyPrefab, door, points, mesh, previousRoom);
                previousRoom = room;
            }

            string scenePath = folder + "/WaveMap.unity";
            if (!EditorSceneManager.SaveScene(scene, scenePath))
            {
                throw new System.InvalidOperationException("웨이브 씬을 저장할 수 없습니다.");
            }

            AssetDatabase.SaveAssets();
            Debug.Log("웨이브 맵 생성 완료: " + scenePath + " / 룸 3개 / NavMesh 데이터 3개");
        }

        static void BuildRoomGeometry(Transform root, int index, Material floor, Material wall, Material obstacle)
        {
            Block("Floor", root, new Vector3(0f, -0.25f, 0f), new Vector3(12f, 0.5f, 12f), floor);
            Block("Left Wall", root, new Vector3(-6f, 1.1f, 0f), new Vector3(0.5f, 2.2f, 12f), wall);
            Block("Right Wall", root, new Vector3(6f, 1.1f, 0f), new Vector3(0.5f, 2.2f, 12f), wall);
            EndWall(root, -6f, index > 0, wall);
            EndWall(root, 6f, index < 2, wall);

            if (index == 0)
            {
                Block("Crate", root, new Vector3(-2.5f, 0.75f, -0.5f), new Vector3(1.5f, 1.5f, 1.5f), obstacle);
            }
            else if (index == 1)
            {
                Block("Left Pillar", root, new Vector3(-2.5f, 1.15f, -1.1f), new Vector3(1.6f, 2.3f, 2.4f), obstacle);
                Block("Right Pillar", root, new Vector3(2.5f, 1.15f, -1.1f), new Vector3(1.6f, 2.3f, 2.4f), obstacle);
            }
            else
            {
                Block("Center Wall", root, new Vector3(0f, 1.1f, -1f), new Vector3(3.6f, 2.2f, 1.4f), obstacle);
                Block("Left Crate", root, new Vector3(-3.7f, 0.75f, -2.7f), new Vector3(1.3f, 1.5f, 1.5f), obstacle);
                Block("Right Crate", root, new Vector3(3.7f, 0.75f, 0f), new Vector3(1.3f, 1.5f, 1.2f), obstacle);
            }
        }

        static void EndWall(Transform root, float z, bool opening, Material material)
        {
            if (opening)
            {
                Block("Opening Left", root, new Vector3(-3.75f, 1.1f, z), new Vector3(4.5f, 2.2f, 0.5f), material);
                Block("Opening Right", root, new Vector3(3.75f, 1.1f, z), new Vector3(4.5f, 2.2f, 0.5f), material);
            }
            else
            {
                Block("End Wall", root, new Vector3(0f, 1.1f, z), new Vector3(12f, 2.2f, 0.5f), material);
            }
        }

        static Transform[] CreateSpawnPoints(Transform room)
        {
            Transform[] points = new Transform[9];
            float[] zPositions = { 3.2f, 4.75f, 1.65f };

            for (int i = 0; i < points.Length; i++)
            {
                GameObject point = new GameObject("Spawn Point " + (i + 1));
                point.transform.SetParent(room, false);
                point.transform.localPosition = new Vector3((i % 3 - 1) * 3.5f, 0f, zPositions[i / 3]);
                points[i] = point.transform;
            }

            return points;
        }

        static NavMeshData BakeRoom(string folder, Transform geometry, Transform[] points,
            NavMeshBuildSettings settings, int roomNumber)
        {
            Physics.SyncTransforms();

            List<NavMeshBuildSource> sources = new List<NavMeshBuildSource>();
            UnityEngine.AI.NavMeshBuilder.CollectSources(geometry, ~0, NavMeshCollectGeometry.PhysicsColliders,
                0, new List<NavMeshBuildMarkup>(), sources);

            Bounds bounds = new Bounds(new Vector3(0f, 1f, 0f), new Vector3(14f, 6f, 14f));
            NavMeshData navMesh = UnityEngine.AI.NavMeshBuilder.BuildNavMeshData(settings, sources, bounds,
                geometry.position, Quaternion.identity);
            if (navMesh == null) throw new System.InvalidOperationException("NavMesh 생성 실패: Room " + roomNumber);

            NavMeshDataInstance instance = NavMesh.AddNavMeshData(navMesh);
            try
            {
                for (int i = 0; i < points.Length; i++)
                {
                    NavMeshHit hit;
                    if (!NavMesh.SamplePosition(points[i].position, out hit, 0.8f, NavMesh.AllAreas))
                    {
                        throw new System.InvalidOperationException("Room " + roomNumber + " Spawn " + (i + 1) + "이 NavMesh 밖입니다.");
                    }
                }
            }
            finally
            {
                if (instance.valid) instance.Remove();
            }

            AssetDatabase.CreateAsset(navMesh, folder + "/Room_" + roomNumber + "_NavMesh.asset");
            return navMesh;
        }

        static WaveEnemy CreateEnemyPrefab(string folder, Material material, int agentType)
        {
            GameObject enemyObject = new GameObject("Enemy");
            NavMeshAgent agent = enemyObject.AddComponent<NavMeshAgent>();
            agent.agentTypeID = agentType;
            agent.enabled = false;
            enemyObject.AddComponent<WaveEnemy>();

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Visual";
            visual.transform.SetParent(enemyObject.transform, false);
            visual.transform.localPosition = Vector3.up;
            visual.GetComponent<Renderer>().sharedMaterial = material;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(enemyObject, folder + "/Enemy.prefab");
            Object.DestroyImmediate(enemyObject);
            return prefab.GetComponent<WaveEnemy>();
        }

        static GameObject Block(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.SetParent(parent, false);
            block.transform.localPosition = position;
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().sharedMaterial = material;
            return block;
        }

        static Material CreateMaterial(string folder, string name, Color color)
        {
            Shader shader = Shader.Find("Standard");

            if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null)
            {
                Shader hdrp = Shader.Find("HDRP/Lit");
                Shader urp = Shader.Find("Universal Render Pipeline/Lit");
                if (hdrp != null) shader = hdrp;
                else if (urp != null) shader = urp;
            }

            Material material = new Material(shader);
            material.color = color;
            AssetDatabase.CreateAsset(material, folder + "/" + name + ".mat");
            return material;
        }
    }
}
