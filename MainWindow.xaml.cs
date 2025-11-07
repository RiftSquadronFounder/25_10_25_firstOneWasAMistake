using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _25_10_25
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public int ProgressValue { get; set; } = 0;
        Thread ProgressThread = null;

        List<string> logs = new List<string>();

        public MainWindow()
        {
            InitializeComponent();
            GUI_ListBoxLogViewer.ItemsSource = logs;
        }

        private void HighPriorityStart_Click(object sender, RoutedEventArgs e)
        {
            

            Thread thread = new Thread(() => { });

            thread = new Thread(() => {
                logs.Insert(0, "Запущен поток с выскоким приоритетом, выставлена задержка 2 секунды");
                Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });
                Thread.Sleep(2000);
                thread.Priority = ThreadPriority.Lowest;
                logs.Insert(0, "Приоритет потока снижен до уровня \"низкий\"");
                Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });
                Thread.Sleep(2000);
                logs.Insert(0, "Униженый поток прекратил свое существование");
                Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });
            }) { Priority = ThreadPriority.Highest };


            thread.Start();
            

        }

        private void WithoutDispatcher_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                logs.Insert(0, "Произведена попытка изменения интерфейса из другого потока без Dispatcher");
                Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });
                Thread thread = new Thread(() => {
                    try
                    {
                        GUI_ProgressBar.Value = 50;

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                });
                thread.Start();
            }
            catch (Exception ex) { 
                MessageBox.Show(ex.Message);
            }
        }

        private void ProgressBarStart_Click(object sender, RoutedEventArgs e)
        {
            if (ProgressThread == null || ProgressThread.ThreadState == ThreadState.Stopped)
            {
                ProgressThread = new Thread(() =>
                {

                    logs.Insert(0, "Поток с ProgressBar запущен");
                    Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });
                    ProgressValue = 0;
                    while (ProgressValue < 100)
                    {
                        ProgressValue++;
                        Dispatcher.Invoke(() => { GUI_ProgressBar.Value = ProgressValue; });
                        Thread.Sleep(50);
                    }
                    logs.Insert(0,"Поток с ProgressBar завершил свою работу");
                    Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });
                    
                });
                ProgressThread.Start();
            }
            else
            {
                logs.Insert(0, "Я не разрешаю запускать сразу два потока с прогрес баром >:(");
                Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });
            }
        }

        private void StartMultipleThreads_Click(object sender, RoutedEventArgs e)
        {
            StartAllThreads();
        }
        private async Task StartAllThreads()
        {
            int counterLow = 0;
            int counterMid = 0;
            int counterHigh = 0;

            Thread threadLow = new Thread(() => {
                logs.Insert(0, "Низкий поток запущен");
                Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });

                while (counterLow < 100)
                {
                    counterLow++;
                    Dispatcher.Invoke(() => { GUI_TextBlock_LowPriority.Text = $"{counterLow}"; });
                    Thread.Sleep(100);
                }
                logs.Insert(0, "Низкий поток завершил работу");
                Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });



            })
            { Priority = ThreadPriority.Lowest };

            Thread threadMid = new Thread(() => {
                logs.Insert(0, "Средний поток запущен");
                Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });

                while (counterMid < 100)
                {
                    counterMid++;
                    Dispatcher.Invoke(() => { GUI_TextBlock_MediumPriority.Text = $"{counterMid}"; });
                    Thread.Sleep(100);
                }
                logs.Insert(0, "Средний поток завершил работу");
                Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });


                threadLow.Join();
            })
            { Priority = ThreadPriority.Normal };

            Thread threadHigh = new Thread(() => {
                logs.Insert(0, "Высокий поток запущен");
                Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });

                while (counterHigh < 100)
                {
                    counterHigh++;
                    Dispatcher.Invoke(() => { GUI_TextBlock_HighestPriority.Text = $"{counterHigh}"; });
                    Thread.Sleep(100);
                }
                logs.Insert(0, "Высокий поток завершил работу");
                Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });


                threadLow.Join();
                threadMid.Join();

                logs.Insert(0, "Все три потока завершились");
                Dispatcher.Invoke(() => { GUI_ListBoxLogViewer.Items.Refresh(); });

            })
            { Priority = ThreadPriority.Highest };
            threadLow.Start();
            threadMid.Start();
            threadHigh.Start();


        }
    }
}