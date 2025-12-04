using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF_QUANLYTHUVIEN_NguyenTrungKien
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        QLTVEntities db = new QLTVEntities();
        private SACH sachChon;

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            cbx_thsach.ItemsSource = db.THELOAIs.ToList();
            DG_Sach.ItemsSource = db.SACHes.ToList();
            cbx_thsach.DisplayMemberPath = "TenTL";
            cbx_thsach.SelectedValuePath = "MaTL";
        }

        public void LoadBlank()
        {
            txt_masach.Text = "";
            txt_search.Text = "";
            txt_tacgia.Text = "";
            txt_tuasach.Text = "";
            txt_namxb.Text = "";
            cbx_thsach.SelectedItem = null;
        }

        public int LayTheLoai()
        {
            if (cbx_thsach.SelectedValue == null) return 0;

            return int.Parse(cbx_thsach.SelectedValue.ToString());
        }

        private void AddBook(object sender, RoutedEventArgs e)
        {
            SACH sach = new SACH
            {
                MaSach = txt_masach.Text,
                NamXB = int.Parse(txt_namxb.Text),
                TacGia = txt_tacgia.Text,
                TuaSach = txt_tuasach.Text,
                MaTL = LayTheLoai()
            };
            db.SACHes.Add(sach);
            db.SaveChanges();
            LoadData();
            LoadBlank();
        }

        private void UpdateBook(object sender, RoutedEventArgs e)
        {
            sachChon.TacGia = txt_tacgia.Text;
            sachChon.NamXB = int.Parse(txt_namxb.Text);
            sachChon.TuaSach = txt_tuasach.Text;
            sachChon.MaTL = int.Parse(cbx_thsach.SelectedValue.ToString());
            db.SaveChanges();
            LoadData();
            LoadBlank();
        }

        private void DeleteBook(object sender, RoutedEventArgs e)
        {
            if(sachChon != null)
            {
                db.SACHes.Remove(sachChon);
                db.SaveChanges();
                LoadData();
                MessageBox.Show("Xoá thành công !","Thành công",MessageBoxButton.OK,MessageBoxImage.Error);
            }
        }

        private void LoadBlank(object sender, RoutedEventArgs e)
        {
            LoadBlank();
            LoadData();
        }

        private void Exit(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void SearchBook(object sender, RoutedEventArgs e)
        {
             if(txt_search.Text != "")
            {
                List<SACH> searchData = new List<SACH>();
                foreach(SACH item in db.SACHes)
                {
                    if(item.MaSach.ToLower() == txt_search.Text.ToLower())
                    {
                        searchData.Add(item);
                    }
                }
                if(searchData.Count > 0)
                {
                    DG_Sach.ItemsSource = searchData;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sách !");
                }
            }
            else
            {
                MessageBox.Show("Bạn vui lòng nhập thông tin mã sách vào ô tìm kiếm trên màn hình.");
            }
        }

        private void DG_Sach_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            sachChon = DG_Sach.SelectedItem as SACH;
            if (sachChon != null)
            {

                txt_masach.Text = sachChon.MaSach;
                txt_tacgia.Text = sachChon.TacGia;
                txt_tuasach.Text = sachChon.TuaSach;
                txt_namxb.Text = sachChon.NamXB + "";
                cbx_thsach.SelectedValue = sachChon.MaTL;
            }
            else return;
            
        
        }
    }
}
