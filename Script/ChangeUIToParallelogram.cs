using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

// ==========================================
// UIメッシュ変形クラス（四角形 → 平行四辺形）
// 機能:
// - UI要素のメッシュを傾斜させて平行四辺形に変更
// - 左寄せ/右寄せを選択可能
// - 角度を調整可能
// ==========================================
[AddComponentMenu("UI/Effects/ChangeUIToParallelogram")]
public class ChangeUIToParallelogram : BaseMeshEffect
{
    [Header("設定")]
    public bool isLeft;                // 左寄せなら true、右寄せなら false
    [Range(0, 75)]
    public int angle = 30;             // 傾斜角度（度数法）

    // ==========================================
    // ModifyMesh(Mesh):
    // - 古い Unity バージョン用
    // - Mesh を直接書き換え
    // ==========================================
    public override void ModifyMesh(Mesh in_mesh)
    {
        if (!this.IsActive()) return;

        List<UIVertex> vertexList = new List<UIVertex>();
        using (VertexHelper vh = new VertexHelper(in_mesh))
        {
            vh.GetUIVertexStream(vertexList);
        }

        ModifyVertices(vertexList);

        using (VertexHelper vh = new VertexHelper())
        {
            vh.AddUIVertexTriangleStream(vertexList);
            vh.FillMesh(in_mesh);
        }
    }

    // ==========================================
    // ModifyMesh(VertexHelper):
    // - 新しい Unity バージョン用
    // - VertexHelper 経由でメッシュ書き換え
    // ==========================================
    public override void ModifyMesh(VertexHelper in_vh)
    {
        if (!this.IsActive()) return;

        List<UIVertex> vertexList = new List<UIVertex>();
        in_vh.GetUIVertexStream(vertexList);

        ModifyVertices(vertexList);

        in_vh.Clear();
        in_vh.AddUIVertexTriangleStream(vertexList);
    }

    // ==========================================
    // ModifyVertices(List<UIVertex>):
    // - 各頂点を平行四辺形に変形
    // - 左右のオフセットを角度に応じて計算
    // ==========================================
    private void ModifyVertices(List<UIVertex> in_vList)
    {
        if (!this.IsActive() || in_vList == null || in_vList.Count == 0) return;

        // 四角形の高さを取得
        float height = in_vList[1].position.y - in_vList[0].position.y;
        float offset = height * Mathf.Tan(Mathf.Deg2Rad * this.angle);

        // 左右オフセットを決定
        float left = isLeft ? offset : 0f;
        float right = isLeft ? 0f : offset;

        // 各頂点のオフセットを作成（UIは6頂点で構成）
        Vector3[] vertexOffsets = new Vector3[]
        {
            new Vector3(left, 0f, 0f),
            new Vector3(right, 0f, 0f),
            new Vector3(right, 0f, 0f),
            new Vector3(right, 0f, 0f),
            new Vector3(left, 0f, 0f),
            new Vector3(left, 0f, 0f)
        };

        // 頂点位置にオフセット加算
        for (int i = 0; i < in_vList.Count; i++)
        {
            UIVertex tmpV = in_vList[i];
            tmpV.position += vertexOffsets[i];
            in_vList[i] = tmpV;
        }
    }
}
