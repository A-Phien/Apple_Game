using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    [System.Serializable]
    public class Slot
    {
        public string id;
        public int price;
        public Button button;
        public TMP_Text label;
    }

    public Slot[] slots;
    public TMP_Text balance;
    public TMP_Text message;

    void OnEnable()
    {
        message.text = "Mở khóa một lần, dùng được trong mọi ván.";
        Refresh();
    }

    void Refresh()
    {
        SaveData data = SaveManager.Load();
        balance.text = data.coins + " xu";
        foreach (Slot slot in slots)
        {
            bool owned = data.unlockedIds.Contains(slot.id);
            bool equipped = data.Equipped(slot.id);
            slot.button.interactable = !equipped && (owned || data.coins >= slot.price);
            slot.label.text = owned ? "Trang bị" : "Mở khóa   " + slot.price + " xu";
            if (equipped) slot.label.text = "Đang dùng";
        }
    }

    public void Select(int index)
    {
        if (index < 0 || index >= slots.Length) return;
        Slot slot = slots[index];
        SaveData data = SaveManager.Load();
        if (data.Equipped(slot.id)) return;
        bool farmer = slot.id == "farmer" || slot.id == "fast" || slot.id == "strong";
        bool basket = slot.id == "bamboo" || slot.id == "wide" || slot.id == "magic";
        bool skin = slot.id == "classic" || slot.id == "spring" || slot.id == "winter";
        if (!farmer && !basket && !skin) return;

        bool owned = data.unlockedIds.Contains(slot.id);
        if (!owned)
        {
            if (slot.price <= 0 || data.coins < slot.price) return;
            data.coins -= slot.price;
            data.unlockedIds.Add(slot.id);
        }
        else if (farmer) data.equippedCharacter = slot.id;
        else if (basket) data.equippedBasket = slot.id;
        else data.equippedSkin = slot.id;

        // Chỉ cập nhật cửa hàng sau khi ghi thành công.
        if (!SaveManager.Save(data)) message.text = "Không lưu được. Hãy kiểm tra ổ đĩa.";
        else message.text = owned ? "Đã trang bị." : "Đã mở khóa! Chọn Trang bị để sử dụng.";
        Refresh();
    }
}
