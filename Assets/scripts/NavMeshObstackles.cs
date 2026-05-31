using Unity.AI.Navigation;
using UnityEngine;

[RequireComponent(typeof(Terrain))]
[RequireComponent(typeof(NavMeshSurface))]
public class NavMeshBakerTerrainTrees : MonoBehaviour
{
    [ContextMenu("CreateTreeDummiesFromTerrain")]
    public void CreateTreeDummiesFromTerrain()
    {
        Terrain terrain = GetComponent<Terrain>();
        TerrainData terrainData = terrain.terrainData;
        Vector3 terrainSize = terrainData.size;
        Vector3 terrainWorldPos = terrain.transform.position;

        ClearTreeDummiesFromTerrain();

        for (int i = 0; i < terrainData.treeInstances.Length; i++)
        {
            TreeInstance tree = terrainData.treeInstances[i];
            TreePrototype prototype = terrainData.treePrototypes[tree.prototypeIndex];

            if (prototype.prefab == null)
                continue;

            Vector3 worldPos = terrainWorldPos + new Vector3(
                tree.position.x * terrainSize.x,
                tree.position.y * terrainSize.y,
                tree.position.z * terrainSize.z
            );

            GameObject treeBakeDummy = new GameObject("TreeBakeDummy_" + i);
            treeBakeDummy.transform.SetParent(transform);
            treeBakeDummy.transform.position = worldPos;
            treeBakeDummy.transform.rotation = Quaternion.identity;

            Collider sourceCollider = prototype.prefab.GetComponentInChildren<Collider>();

            Vector3 localCenter = Vector3.zero;
            Vector3 localSize = Vector3.one;

            if (sourceCollider != null)
            {
                GetColliderBox(sourceCollider, out localCenter, out localSize);
            }
            else
            {
                Renderer renderer = prototype.prefab.GetComponentInChildren<Renderer>();

                if (renderer != null)
                {
                    Bounds bounds = renderer.bounds;
                    localCenter = Vector3.up * (bounds.size.y * 0.5f);
                    localSize = bounds.size;
                }
                else
                {
                    localCenter = new Vector3(0f, 0.5f, 0f);
                    localSize = new Vector3(1f, 1f, 1f);
                }
            }

            localSize = Vector3.Scale(localSize, new Vector3(tree.widthScale, tree.heightScale, tree.widthScale));
            localCenter = Vector3.Scale(localCenter, new Vector3(tree.widthScale, tree.heightScale, tree.widthScale));

            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "ObstacleBox";
            cube.transform.SetParent(treeBakeDummy.transform);
            cube.transform.localPosition = localCenter;
            cube.transform.localRotation = Quaternion.identity;
            cube.transform.localScale = localSize;

            // Делает область непроходимой при Bake
            NavMeshModifier modifier = cube.AddComponent<NavMeshModifier>();
            modifier.overrideArea = true;
            modifier.area = 1; // 1 = Not Walkable

            // Чтобы кубы не было видно
            MeshRenderer rendererCube = cube.GetComponent<MeshRenderer>();
            if (rendererCube != null)
            {
                rendererCube.enabled = false;
            }
        }
    }

    private void GetColliderBox(Collider col, out Vector3 center, out Vector3 size)
    {
        center = Vector3.zero;
        size = Vector3.one;

        if (col is BoxCollider box)
        {
            center = box.center;
            size = box.size;
            return;
        }

        if (col is CapsuleCollider capsule)
        {
            center = capsule.center;

            switch (capsule.direction)
            {
                case 0:
                    size = new Vector3(capsule.height, capsule.radius * 2f, capsule.radius * 2f);
                    break;
                case 1:
                    size = new Vector3(capsule.radius * 2f, capsule.height, capsule.radius * 2f);
                    break;
                case 2:
                    size = new Vector3(capsule.radius * 2f, capsule.radius * 2f, capsule.height);
                    break;
            }
            return;
        }

        if (col is SphereCollider sphere)
        {
            center = sphere.center;
            float d = sphere.radius * 2f;
            size = new Vector3(d, d, d);
            return;
        }

        if (col is MeshCollider meshCol)
        {
            Bounds b = meshCol.sharedMesh != null ? meshCol.sharedMesh.bounds : new Bounds(Vector3.zero, Vector3.one);
            center = b.center;
            size = b.size;
            return;
        }

        Bounds bounds = col.bounds;
        center = Vector3.up * (bounds.size.y * 0.5f);
        size = bounds.size;
    }

    [ContextMenu("ClearTreeDummiesFromTerrain")]
    public void ClearTreeDummiesFromTerrain()
    {
        GameObject[] children = new GameObject[transform.childCount];

        for (int i = 0; i < transform.childCount; i++)
        {
            children[i] = transform.GetChild(i).gameObject;
        }

        foreach (GameObject child in children)
        {
            DestroyImmediate(child);
        }
    }
}