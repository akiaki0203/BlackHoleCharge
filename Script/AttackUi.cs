using UnityEngine.UI;
using UnityEngine;

// ==========================================
// 攻撃UI管理クラス
// 機能:
// - 攻撃モードの選択状態を視覚的に表示
// - 選択中は白、非選択時は灰色で着色
// ==========================================
public class AttackUi : MonoBehaviour
{
    [SerializeField] private Image image;                // UI Image コンポーネント
    [SerializeField] private Color selectedColor = Color.white; // 選択時の色
    [SerializeField] private Color unselectedColor = Color.gray; // 非選択時の色

    // ==========================================
    // Awake(): 初期化処理
    // 流れ:
    // 1. Image コンポーネントを取得
    // ==========================================
    private void Awake()
    {
        image = GetComponent<Image>();
    }

    // ==========================================
    // SetSelected(isSelected): 選択状態の更新
    // 流れ:
    // 1. true → selectedColor を適用
    // 2. false → unselectedColor を適用
    // ==========================================
    public void SetSelected(bool isSelected)
    {
        image.color = isSelected ? selectedColor : unselectedColor;
    }
}
