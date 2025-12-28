using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls; // Cần thêm cái này để dùng Button, TextBlock

namespace MySuperTools
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // --- HÀM TÌM KIẾM REAL-TIME ---
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // 1. Lấy từ khóa người dùng nhập và chuyển về chữ thường để so sánh cho dễ
            string keyword = SearchBox.Text.ToLower().Trim();

            // 2. Duyệt qua tất cả các nút (Button) đang có trong danh sách (AppContainer)
            foreach (var child in AppContainer.Children)
            {
                if (child is Button btn)
                {
                    // 3. Tìm cái TextBlock chứa tên ứng dụng bên trong Button
                    // Cấu trúc của chúng ta là: Button -> StackPanel -> TextBlock
                    if (btn.Content is StackPanel stackPanel)
                    {
                        foreach (var item in stackPanel.Children)
                        {
                            if (item is TextBlock textBlock)
                            {
                                // 4. Lấy tên ứng dụng và kiểm tra
                                string appName = textBlock.Text.ToLower();

                                if (string.IsNullOrEmpty(keyword) || appName.Contains(keyword))
                                {
                                    // Nếu từ khóa rỗng (chưa nhập gì) HOẶC tên có chứa từ khóa -> Hiện
                                    btn.Visibility = Visibility.Visible;
                                }
                                else
                                {
                                    // Không trùng -> Ẩn
                                    btn.Visibility = Visibility.Collapsed;
                                }
                            }
                        }
                    }
                }
            }
        }

        // --- HÀM DÙNG CHUNG: MỞ ỨNG DỤNG AN TOÀN ---
        private void OpenApp(string pathOrCommand)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = pathOrCommand,
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể mở ứng dụng!\nLỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // --- CÁC SỰ KIỆN CLICK (GIỮ NGUYÊN) ---

        private void Button_Browser_Click(object sender, RoutedEventArgs e)
        {
            OpenApp("https://www.google.com");
        }

        private void Button_Calculator_Click(object sender, RoutedEventArgs e)
        {
            OpenApp("calc");
        }

        private void Button_Calendar_Click(object sender, RoutedEventArgs e)
        {
            OpenApp("outlookcal:");
        }

        private void Button_Mail_Click(object sender, RoutedEventArgs e)
        {
            OpenApp("mailto:");
        }

        private void Button_Music_Click(object sender, RoutedEventArgs e)
        {
            OpenApp("https://music.youtube.com");
        }

        private void Button_Settings_Click(object sender, RoutedEventArgs e)
        {
            OpenApp("ms-settings:");
        }

        private void Button_Files_Click(object sender, RoutedEventArgs e)
        {
            OpenApp("explorer.exe");
        }

        private void Button_Camera_Click(object sender, RoutedEventArgs e)
        {
            OpenApp("microsoft.windows.camera:");
        }
    }
}