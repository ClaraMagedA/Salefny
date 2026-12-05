using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SalefnyMVC.Migrations
{
    /// <inheritdoc />
    public partial class AddSixDemoItemImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.InsertData(
                table: "ItemImages",
                columns: new[] { "Id", "AngleIndex", "ImagePath", "ItemId" },
                values: new object[,]
                {
                    { 1011, 1, "/images/demo/101/angle-1.jpg", 101 },
                    { 1012, 2, "/images/demo/101/angle-2.jpg", 101 },
                    { 1013, 3, "/images/demo/101/angle-3.jpg", 101 },
                    { 1014, 4, "/images/demo/101/angle-4.jpg", 101 },
                    { 1015, 5, "/images/demo/101/angle-5.jpg", 101 },
                    { 1016, 6, "/images/demo/101/angle-6.jpg", 101 },
                    { 1021, 1, "/images/demo/102/angle-1.jpg", 102 },
                    { 1022, 2, "/images/demo/102/angle-2.jpg", 102 },
                    { 1023, 3, "/images/demo/102/angle-3.jpg", 102 },
                    { 1024, 4, "/images/demo/102/angle-4.jpg", 102 },
                    { 1025, 5, "/images/demo/102/angle-5.jpg", 102 },
                    { 1026, 6, "/images/demo/102/angle-6.jpg", 102 },
                    { 1031, 1, "/images/demo/103/angle-1.jpg", 103 },
                    { 1032, 2, "/images/demo/103/angle-2.jpg", 103 },
                    { 1033, 3, "/images/demo/103/angle-3.jpg", 103 },
                    { 1034, 4, "/images/demo/103/angle-4.jpg", 103 },
                    { 1035, 5, "/images/demo/103/angle-5.jpg", 103 },
                    { 1036, 6, "/images/demo/103/angle-6.jpg", 103 },
                    { 1041, 1, "/images/demo/104/angle-1.jpg", 104 },
                    { 1042, 2, "/images/demo/104/angle-2.jpg", 104 },
                    { 1043, 3, "/images/demo/104/angle-3.jpg", 104 },
                    { 1044, 4, "/images/demo/104/angle-4.jpg", 104 },
                    { 1045, 5, "/images/demo/104/angle-5.jpg", 104 },
                    { 1046, 6, "/images/demo/104/angle-6.jpg", 104 },
                    { 1051, 1, "/images/demo/105/angle-1.jpg", 105 },
                    { 1052, 2, "/images/demo/105/angle-2.jpg", 105 },
                    { 1053, 3, "/images/demo/105/angle-3.jpg", 105 },
                    { 1054, 4, "/images/demo/105/angle-4.jpg", 105 },
                    { 1055, 5, "/images/demo/105/angle-5.jpg", 105 },
                    { 1056, 6, "/images/demo/105/angle-6.jpg", 105 },
                    { 1061, 1, "/images/demo/106/angle-1.jpg", 106 },
                    { 1062, 2, "/images/demo/106/angle-2.jpg", 106 },
                    { 1063, 3, "/images/demo/106/angle-3.jpg", 106 },
                    { 1064, 4, "/images/demo/106/angle-4.jpg", 106 },
                    { 1065, 5, "/images/demo/106/angle-5.jpg", 106 },
                    { 1066, 6, "/images/demo/106/angle-6.jpg", 106 },
                    { 1071, 1, "/images/demo/107/angle-1.jpg", 107 },
                    { 1072, 2, "/images/demo/107/angle-2.jpg", 107 },
                    { 1073, 3, "/images/demo/107/angle-3.jpg", 107 },
                    { 1074, 4, "/images/demo/107/angle-4.jpg", 107 },
                    { 1075, 5, "/images/demo/107/angle-5.jpg", 107 },
                    { 1076, 6, "/images/demo/107/angle-6.jpg", 107 },
                    { 1081, 1, "/images/demo/108/angle-1.jpg", 108 },
                    { 1082, 2, "/images/demo/108/angle-2.jpg", 108 },
                    { 1083, 3, "/images/demo/108/angle-3.jpg", 108 },
                    { 1084, 4, "/images/demo/108/angle-4.jpg", 108 },
                    { 1085, 5, "/images/demo/108/angle-5.jpg", 108 },
                    { 1086, 6, "/images/demo/108/angle-6.jpg", 108 },
                    { 1091, 1, "/images/demo/109/angle-1.jpg", 109 },
                    { 1092, 2, "/images/demo/109/angle-2.jpg", 109 },
                    { 1093, 3, "/images/demo/109/angle-3.jpg", 109 },
                    { 1094, 4, "/images/demo/109/angle-4.jpg", 109 },
                    { 1095, 5, "/images/demo/109/angle-5.jpg", 109 },
                    { 1096, 6, "/images/demo/109/angle-6.jpg", 109 },
                    { 1101, 1, "/images/demo/110/angle-1.png", 110 },
                    { 1102, 2, "/images/demo/110/angle-2.png", 110 },
                    { 1103, 3, "/images/demo/110/angle-3.png", 110 },
                    { 1104, 4, "/images/demo/110/angle-4.png", 110 },
                    { 1105, 5, "/images/demo/110/angle-5.png", 110 },
                    { 1106, 6, "/images/demo/110/angle-6.png", 110 },
                    { 1111, 1, "/images/demo/111/angle-1.jpg", 111 },
                    { 1112, 2, "/images/demo/111/angle-2.jpg", 111 },
                    { 1113, 3, "/images/demo/111/angle-3.jpg", 111 },
                    { 1114, 4, "/images/demo/111/angle-4.jpg", 111 },
                    { 1115, 5, "/images/demo/111/angle-5.jpg", 111 },
                    { 1116, 6, "/images/demo/111/angle-6.jpg", 111 },
                    { 1121, 1, "/images/demo/112/angle-1.jpg", 112 },
                    { 1122, 2, "/images/demo/112/angle-2.jpg", 112 },
                    { 1123, 3, "/images/demo/112/angle-3.jpg", 112 },
                    { 1124, 4, "/images/demo/112/angle-4.jpg", 112 },
                    { 1125, 5, "/images/demo/112/angle-5.jpg", 112 },
                    { 1126, 6, "/images/demo/112/angle-6.jpg", 112 },
                    { 1131, 1, "/images/demo/113/angle-1.jpg", 113 },
                    { 1132, 2, "/images/demo/113/angle-2.jpg", 113 },
                    { 1133, 3, "/images/demo/113/angle-3.jpg", 113 },
                    { 1134, 4, "/images/demo/113/angle-4.jpg", 113 },
                    { 1135, 5, "/images/demo/113/angle-5.jpg", 113 },
                    { 1136, 6, "/images/demo/113/angle-6.jpg", 113 },
                    { 1141, 1, "/images/demo/114/angle-1.jpg", 114 },
                    { 1142, 2, "/images/demo/114/angle-2.jpg", 114 },
                    { 1143, 3, "/images/demo/114/angle-3.jpg", 114 },
                    { 1144, 4, "/images/demo/114/angle-4.jpg", 114 },
                    { 1145, 5, "/images/demo/114/angle-5.jpg", 114 },
                    { 1146, 6, "/images/demo/114/angle-6.jpg", 114 },
                    { 1151, 1, "/images/demo/115/angle-1.jpg", 115 },
                    { 1152, 2, "/images/demo/115/angle-2.jpg", 115 },
                    { 1153, 3, "/images/demo/115/angle-3.jpg", 115 },
                    { 1154, 4, "/images/demo/115/angle-4.jpg", 115 },
                    { 1155, 5, "/images/demo/115/angle-5.jpg", 115 },
                    { 1156, 6, "/images/demo/115/angle-6.jpg", 115 },
                    { 1161, 1, "/images/demo/116/angle-1.jpg", 116 },
                    { 1162, 2, "/images/demo/116/angle-2.jpg", 116 },
                    { 1163, 3, "/images/demo/116/angle-3.jpg", 116 },
                    { 1164, 4, "/images/demo/116/angle-4.jpg", 116 },
                    { 1165, 5, "/images/demo/116/angle-5.jpg", 116 },
                    { 1166, 6, "/images/demo/116/angle-6.jpg", 116 },
                    { 1171, 1, "/images/demo/117/angle-1.jpg", 117 },
                    { 1172, 2, "/images/demo/117/angle-2.jpg", 117 },
                    { 1173, 3, "/images/demo/117/angle-3.jpg", 117 },
                    { 1174, 4, "/images/demo/117/angle-4.jpg", 117 },
                    { 1175, 5, "/images/demo/117/angle-5.jpg", 117 },
                    { 1176, 6, "/images/demo/117/angle-6.jpg", 117 },
                    { 1181, 1, "/images/demo/118/angle-1.jpg", 118 },
                    { 1182, 2, "/images/demo/118/angle-2.jpg", 118 },
                    { 1183, 3, "/images/demo/118/angle-3.jpg", 118 },
                    { 1184, 4, "/images/demo/118/angle-4.jpg", 118 },
                    { 1185, 5, "/images/demo/118/angle-5.jpg", 118 },
                    { 1186, 6, "/images/demo/118/angle-6.jpg", 118 },
                    { 1191, 1, "/images/demo/119/angle-1.jpg", 119 },
                    { 1192, 2, "/images/demo/119/angle-2.jpg", 119 },
                    { 1193, 3, "/images/demo/119/angle-3.jpg", 119 },
                    { 1194, 4, "/images/demo/119/angle-4.jpg", 119 },
                    { 1195, 5, "/images/demo/119/angle-5.jpg", 119 },
                    { 1196, 6, "/images/demo/119/angle-6.jpg", 119 },
                    { 1201, 1, "/images/demo/120/angle-1.jpg", 120 },
                    { 1202, 2, "/images/demo/120/angle-2.jpg", 120 },
                    { 1203, 3, "/images/demo/120/angle-3.jpg", 120 },
                    { 1204, 4, "/images/demo/120/angle-4.jpg", 120 },
                    { 1205, 5, "/images/demo/120/angle-5.jpg", 120 },
                    { 1206, 6, "/images/demo/120/angle-6.jpg", 120 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1015);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1016);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1021);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1022);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1023);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1024);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1025);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1026);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1031);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1032);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1033);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1034);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1035);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1036);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1041);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1042);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1043);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1044);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1045);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1046);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1051);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1052);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1053);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1054);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1055);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1056);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1061);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1062);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1063);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1064);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1065);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1066);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1071);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1072);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1073);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1074);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1075);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1076);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1081);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1082);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1083);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1084);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1085);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1086);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1091);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1092);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1093);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1094);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1095);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1096);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1101);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1102);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1103);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1104);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1105);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1106);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1111);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1112);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1113);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1114);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1115);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1116);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1121);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1122);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1123);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1124);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1125);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1126);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1131);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1132);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1133);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1134);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1135);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1136);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1141);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1142);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1143);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1144);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1145);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1146);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1151);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1152);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1153);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1154);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1155);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1156);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1161);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1162);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1163);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1164);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1165);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1166);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1171);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1172);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1173);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1174);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1175);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1176);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1181);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1182);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1183);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1184);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1185);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1186);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1191);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1192);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1193);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1194);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1195);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1196);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1201);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1202);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1203);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1204);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1205);

            migrationBuilder.DeleteData(
                table: "ItemImages",
                keyColumn: "Id",
                keyValue: 1206);

            migrationBuilder.InsertData(
                table: "ItemImages",
                columns: new[] { "Id", "AngleIndex", "ImagePath", "ItemId" },
                values: new object[,]
                {
                    { 101, 1, "https://images.unsplash.com/photo-1516035069371-29a1b244cc32?auto=format&fit=crop&w=600&q=80", 101 },
                    { 102, 1, "https://images.unsplash.com/photo-1504280390367-361c6d9f38f4?auto=format&fit=crop&w=600&q=80", 102 },
                    { 103, 1, "/images/projector-4K.png", 103 },
                    { 104, 1, "/images/hiking-backpack.png", 104 },
                    { 105, 1, "https://images.unsplash.com/photo-1583394838336-acd977736f90?auto=format&fit=crop&w=600&q=80", 105 },
                    { 106, 1, "https://images.unsplash.com/photo-1526170375885-4d8ecf77b99f?auto=format&fit=crop&w=600&q=80", 106 },
                    { 107, 1, "/images/esspresso-machine.png", 107 },
                    { 108, 1, "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?auto=format&fit=crop&w=600&q=80", 108 },
                    { 109, 1, "https://images.unsplash.com/photo-1503602642458-232111445657?auto=format&fit=crop&w=600&q=80", 109 },
                    { 110, 1, "/images/drone-dji-air3.png", 110 },
                    { 111, 1, "/images/mountain-bike.png", 111 },
                    { 112, 1, "/images/digital-thermometer.png", 112 },
                    { 113, 1, "https://images.unsplash.com/photo-1504148455328-c376907d081c?auto=format&fit=crop&w=600&q=80", 113 },
                    { 114, 1, "https://images.unsplash.com/photo-1478131143081-80f7f84ca84d?auto=format&fit=crop&w=600&q=80", 114 },
                    { 115, 1, "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?auto=format&fit=crop&w=600&q=80", 115 },
                    { 116, 1, "https://images.unsplash.com/photo-1499933374294-4584851497cc?auto=format&fit=crop&w=600&q=80", 116 },
                    { 117, 1, "/images/electric-grill.png", 117 },
                    { 118, 1, "/images/steam-cleaner.png", 118 },
                    { 119, 1, "https://images.unsplash.com/photo-1567899378494-47b22a2ae96a?auto=format&fit=crop&w=600&q=80", 119 },
                    { 120, 1, "https://images.unsplash.com/photo-1481627834876-b7833e8f5570?auto=format&fit=crop&w=600&q=80", 120 }
                });
        }
    }
}
