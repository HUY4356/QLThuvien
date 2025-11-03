namespace QLThuvien.Models
{
    public enum RoomStatus
    {
        Trong = 0,
        DangSuDung = 1,
        DuocThue = DangSuDung, // alias cho tương thích view
        BaoTri = 2
    }

    public enum RoomType
    {
        Nhom = 0,
        CaNhan = 1,
        BanCuaSo = 2,
        Rieng = 3,
        Vip = 4,
        Thue = 5   // <-- thêm giá trị này
    }
}
