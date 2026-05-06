using System;
using System.Windows.Forms;

namespace project1
{
    public partial class Form1 : Form
    {
        User currentUser;
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnwatch_Click(object sender, EventArgs e)
        {
            // التأكد من إدخال البيانات
            if (string.IsNullOrEmpty(textusername.Text) || string.IsNullOrEmpty(TextMovieTitle.Text))
            {
                MessageBox.Show("Please fill in the Username and Movie Title!");
                return;
            }

            // إنشاء المستخدم إذا كان أول مرة يشاهد
            if (currentUser == null)
            {
                currentUser = new User(textusername.Text);
            }

            // إنشاء الفيلم وتحديث عدد المشاهدات
            Movie movie = new Movie(TextMovieTitle.Text, textgenre.Text, (int)NumRating.Value);
            currentUser.Watch();

            // تحديث الواجهة والـ ListBox
            lblwatchcount.Text = currentUser.WatchCount.ToString();
            lstlog.Items.Add($"{currentUser.Name} is watching: {movie.Title}");
        }
       

        public class Movie
        {
            public string Title { get; set; }
            public string Genre { get; set; }
            private int _rating;
            public int Rating
            {
                get => _rating;
                set { if (value >= 1 && value <= 10) _rating = value; }
            }
            public Movie(string title, string genre, int rate)
            {
                Title = title; Genre = genre; Rating = rate;
            }
        }

        public class User
        {
            public string Name { get; set; }
            public int WatchCount { get; private set; }
            public User(string name) { Name = name; WatchCount = 0; }
            public void Watch() => WatchCount++;
        }

        private void btnrate_Click(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                MessageBox.Show("Please watch a movie first!");
                return;
            }

            int rateValue = (int)NumRating.Value;
            string movieTitle = TextMovieTitle.Text;

            // عرض التقييم في الـ ListBox
            lstlog.Items.Add($"{currentUser.Name} rated {movieTitle} with {rateValue}/10");
        }
    }
    
}
