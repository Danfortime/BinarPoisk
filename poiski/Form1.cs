using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace poiski
{
    public partial class Form1 : Form
    {
        private int[] chisla;
        private Stopwatch stopwatch = new Stopwatch();

        public Form1()
        {
            InitializeComponent();
            this.BackColor = System.Drawing.Color.Pink;

            
            foreach (Control control in this.Controls)
            {
                control.BackColor = System.Drawing.Color.Yellow;
            }
        }

        private void btnSetArray_Click(object sender, EventArgs e)
        {
            try
            {
                chisla = txtArrayInput.Text.Split(' ')
                                            .Select(int.Parse)
                                            .ToArray();
                lblStatus.Text = "массив установлен";
            }
            catch
            {
                MessageBox.Show("числа через пробел!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (chisla == null || chisla.Length == 0)
            {
                MessageBox.Show("задайте массив!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSearchNumber.Text, out int cel))
            {
                MessageBox.Show("введите норм число для поиска!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = -1;
            lstSteps.Items.Clear();
            stopwatch.Restart();

            if (rbLinear.Checked)
                index = lineynaya(chisla, cel);
            else if (rbBinary.Checked)
            {
                sortArray(chisla);  
                index = dvoichnaya(chisla, cel);
            }
            else if (rbTernary.Checked)
            {
                sortArray(chisla); 
                index = ternarnaya(chisla, cel, 0, chisla.Length - 1);
            }

            stopwatch.Stop();
            lblTimeElapsed.Text = $"время выполнения: {stopwatch.Elapsed.TotalMilliseconds} мс";

            
            lstSteps.Items.Add("Отсортированный массив:");
            foreach (var item in chisla)
            {
                lstSteps.Items.Add(item);
            }

            if (index != -1)
            {
                lstSteps.Items.Add($"\nЧисло {cel} найдено на индексе {index}.");
            }
            else
            {
                lstSteps.Items.Add($"\nЧисло {cel} не найдено.");
            }
        }

        private int lineynaya(int[] arr, int cel)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                lstSteps.Items.Add($"проверяем {arr[i]} на индексе {i}");
                if (arr[i] == cel)
                    return i;
            }
            return -1;
        }

        private int dvoichnaya(int[] arr, int cel)
        {
            int left = 0, right = arr.Length - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                lstSteps.Items.Add($"проверяем середину: {arr[mid]} на индексе {mid}");

                if (arr[mid] == cel) return mid;
                if (arr[mid] < cel) left = mid + 1;
                else right = mid - 1;
            }
            return -1;
        }

        private int ternarnaya(int[] arr, int cel, int left, int right)
        {
            while (left <= right)
            {
                int mid1 = left + (right - left) / 3;
                int mid2 = right - (right - left) / 3;
                lstSteps.Items.Add($"проверяем {arr[mid1]} на индексе {mid1} и {arr[mid2]} на индексе {mid2}");

                if (arr[mid1] == cel) return mid1;
                if (arr[mid2] == cel) return mid2;

                if (cel < arr[mid1]) right = mid1 - 1;
                else if (cel > arr[mid2]) left = mid2 + 1;
                else
                {
                    left = mid1 + 1;
                    right = mid2 - 1;
                }
            }
            return -1;
        }

        private void sortArray(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }
    }
}
