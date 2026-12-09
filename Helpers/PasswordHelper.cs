using System;
using System.Security.Cryptography;
using System.Text;

namespace PerfumeShop.Helpers
{
    /// <summary>
    /// Băm và kiểm tra mật khẩu bằng SHA-256 + salt ngẫu nhiên cho từng người dùng.
    /// Định dạng lưu trong cột Users.PasswordHash:  base64(salt):base64(SHA256(salt + mật khẩu))
    /// (khoảng 70 ký tự, nằm gọn trong varchar(256)).
    /// </summary>
    public static class PasswordHelper
    {
        private const int SaltSize = 16; // 16 byte = 128 bit

        /// <summary>Tạo chuỗi băm mới (salt mới) để lưu vào PasswordHash.</summary>
        public static string Hash(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(Compute(salt, password));
        }

        /// <summary>Kiểm tra mật khẩu người dùng nhập có khớp với chuỗi đã lưu hay không.</summary>
        public static bool Verify(string password, string stored)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored)) return false;

            string[] parts = stored.Trim().Split(':');
            if (parts.Length != 2) return false;

            byte[] salt;
            byte[] expected;
            try
            {
                salt = Convert.FromBase64String(parts[0]);
                expected = Convert.FromBase64String(parts[1]);
            }
            catch (FormatException)
            {
                return false; // dữ liệu cũ không đúng định dạng -> coi như sai mật khẩu
            }

            return FixedTimeEquals(Compute(salt, password), expected);
        }

        private static byte[] Compute(byte[] salt, string password)
        {
            byte[] pw = Encoding.UTF8.GetBytes(password);
            byte[] all = new byte[salt.Length + pw.Length];
            Buffer.BlockCopy(salt, 0, all, 0, salt.Length);
            Buffer.BlockCopy(pw, 0, all, salt.Length, pw.Length);

            using (var sha = SHA256.Create())
            {
                return sha.ComputeHash(all);
            }
        }

        /// <summary>So sánh hai mảng byte trong thời gian không phụ thuộc vị trí khác nhau.</summary>
        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
    }
}
