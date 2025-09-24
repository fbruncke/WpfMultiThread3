using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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

namespace WpfMultiThread3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Thread pool using TPL (Task Parallel library) , from .NET 4.5
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Task<string> task = Task.Factory.StartNew<string>
                (() => DownloadString("http://www.google.com/"));   //http://www.google.com/

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Do something else");
                Thread.Sleep(5);
            }            

            string result = task.Result;    //<-- now we are waiting for the thread to finish
            Console.WriteLine("result:" + result);
            tbWeb.Text = result;

            //Task<string> task2 =  Task.Run( (() => DownloadString("http://www.google.com/")));
            //string so = task2.Result;
        }

        static string DownloadString(string uri)
        {
            using (var wc = new System.Net.WebClient())
                return wc.DownloadString(uri);
        }

        /// <summary>
        /// Thread pool, prior to net 4
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            //ThreadPool.QueueUserWorkItem(go);
            ThreadPool.QueueUserWorkItem(go, "Hi class");

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Do something else");
                Thread.Sleep(10);
            }
        }

        private void go(object data)
        {
            for (int i = 0; i < 10; i++)
            {
                Thread.Sleep(10);
                Console.WriteLine("Hello from the thread pool! " + data);
            }
        }
    }
}
