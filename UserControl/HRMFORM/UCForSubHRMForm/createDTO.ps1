$classes = @(
    "ACTIVITILOG",
    "BIENDONGTHITHUONGTHEONAM",
    "CHAMCONG",
    "CONFIRMAUTHOR",
    "CongViecModel",
    "DANHGIATOANCUC",
    "DichVuModel",
    "DSBANGCAP",
    "DSCHUYENMON",
    "DSKYNANG",
    "DSNGAYLE",
    "DSNGONNGU",
    "DSTHUONGPHAT",
    "DTDICHVU",
    "DTDUAN",
    "DTTHEOKV",
    "DTTHEOLHCT",
    "DUAN",
    "DuanModel",
    "DUANTHEOHOPDONG",
    "FlagHJM_Add",
    "HOPDONG",
    "KHACHHANG",
    "LICHLAMVIEC",
    "LichLamViecModel",
    "LUONG",
    "NHANTHAN",
    "NHANVIEN",
    "NVDAModel",
    "PHONGBAN",
    "RUIRO",
    "THONGTINBAOHIEM",
    "ThongTinDuAn",
    "THONGTINLIENHE",
    "THONGTINSUCKHOE",
    "ThuNhapNhanVien",
    "USERS",
    "VITRICONGVIEC"
)

foreach ($c in $classes) {
    $code = @"
using System;
using System.Data;
using System.Data.SqlClient;

namespace DTO
{
    public class $c
    {
        // TODO: Implement DTO logic for $c
    }
}
"@
    Set-Content -Path "$c.cs" -Value $code
    Write-Host "✅ Created $c.cs"
}
