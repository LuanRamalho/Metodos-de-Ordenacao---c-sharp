using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OrdenacaoVisual
{
    public partial class Form1 : Form
    {
        private List<int> numeros = new List<int>();
        private int indexSendoProcessado = -1;
        private int indexComparacao = -1;
        private bool ordenando = false;

        // Componentes da UI
        private TextBox txtNumeros;
        private ComboBox cbMetodos;
        private Button btnOrdenar;
        private Panel painelGrafico;

        public Form1()
        {
            this.Text = "Visualizador de Algoritmos de Ordenação";
            this.Size = new Size(800, 500);
            this.BackColor = Color.Black;
            ConfigurarComponentes();
        }

        private void ConfigurarComponentes()
        {
            Label lbl = new Label { Text = "Números (ex: 5,-23,4):", Left = 10, Top = 15, ForeColor = Color.White, Width = 150 };
            txtNumeros = new TextBox { Left = 160, Top = 12, Width = 250, Text = "5, -23, 4, 16, -7, 8, 30, 12, -15, 22" };
            
            cbMetodos = new ComboBox { Left = 420, Top = 12, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cbMetodos.Items.AddRange(new string[] { "Bubble Sort", "Heap Sort", "Insertion Sort", "Quick Sort", "Selection Sort", "Shell Sort" });
            cbMetodos.SelectedIndex = 0;

            btnOrdenar = new Button { Text = "Ordenar", Left = 580, Top = 10, Width = 100, BackColor = Color.Cyan, FlatStyle = FlatStyle.Flat };
            btnOrdenar.Click += async (s, e) => await IniciarOrdenacao();

            painelGrafico = new Panel { Left = 10, Top = 50, Width = 760, Height = 380, BackColor = Color.FromArgb(20, 20, 20) };
            painelGrafico.Paint += PainelGrafico_Paint;

            this.Controls.AddRange(new Control[] { lbl, txtNumeros, cbMetodos, btnOrdenar, painelGrafico });
        }

        private async Task IniciarOrdenacao()
        {
            if (ordenando) return;
            
            try {
                numeros = txtNumeros.Text.Split(',').Select(n => int.Parse(n.Trim())).ToList();
            } catch {
                MessageBox.Show("Por favor, insira números válidos separados por vírgula.");
                return;
            }

            ordenando = true;
            string metodo = cbMetodos.SelectedItem.ToString();

            switch (metodo)
            {
                case "Bubble Sort": await BubbleSort(); break;
                case "Selection Sort": await SelectionSort(); break;
                case "Insertion Sort": await InsertionSort(); break;
                case "Shell Sort": await ShellSort(); break;
                case "Quick Sort": await QuickSort(0, numeros.Count - 1); break;
                case "Heap Sort": await HeapSort(); break;
            }

            indexSendoProcessado = -1;
            indexComparacao = -1;
            ordenando = false;
            painelGrafico.Invalidate();
            MessageBox.Show($"{metodo} concluído!");
        }

        private async Task Redesenhar(int processando, int comparando = -1)
        {
            indexSendoProcessado = processando;
            indexComparacao = comparando;
            painelGrafico.Invalidate();
            await Task.Delay(200); // Velocidade da animação
        }

        private void PainelGrafico_Paint(object sender, PaintEventArgs e)
        {
            if (numeros.Count == 0) return;

            Graphics g = e.Graphics;
            int larguraBarra = painelGrafico.Width / numeros.Count;
            int maxAbs = numeros.Select(Math.Abs).Max();
            if (maxAbs == 0) maxAbs = 1;
            
            int zeroY = painelGrafico.Height / 2;

            for (int i = 0; i < numeros.Count; i++)
            {
                int altura = (int)((double)numeros[i] / maxAbs * (painelGrafico.Height / 2.2));
                Rectangle rect;
                
                if (altura >= 0)
                    rect = new Rectangle(i * larguraBarra, zeroY - altura, larguraBarra - 2, altura);
                else
                    rect = new Rectangle(i * larguraBarra, zeroY, larguraBarra - 2, Math.Abs(altura));

                Brush cor = Brushes.Cyan;
                if (i == indexSendoProcessado) cor = Brushes.Yellow;
                if (i == indexComparacao) cor = Brushes.Magenta;

                g.FillRectangle(cor, rect);
                g.DrawString(numeros[i].ToString(), this.Font, Brushes.White, i * larguraBarra, zeroY - (altura >= 0 ? altura + 15 : altura - 5));
            }
            // Linha do horizonte (zero)
            g.DrawLine(Pens.Gray, 0, zeroY, painelGrafico.Width, zeroY);
        }

        #region Algoritmos de Ordenação

        private async Task BubbleSort()
        {
            for (int i = 0; i < numeros.Count - 1; i++)
                for (int j = 0; j < numeros.Count - i - 1; j++)
                {
                    if (numeros[j] > numeros[j + 1])
                    {
                        int temp = numeros[j];
                        numeros[j] = numeros[j + 1];
                        numeros[j + 1] = temp;
                    }
                    await Redesenhar(j, j + 1);
                }
        }

        private async Task SelectionSort()
        {
            for (int i = 0; i < numeros.Count - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < numeros.Count; j++)
                {
                    if (numeros[j] < numeros[minIdx]) minIdx = j;
                    await Redesenhar(i, j);
                }
                int temp = numeros[minIdx];
                numeros[minIdx] = numeros[i];
                numeros[i] = temp;
            }
        }

        private async Task InsertionSort()
        {
            for (int i = 1; i < numeros.Count; i++)
            {
                int chave = numeros[i];
                int j = i - 1;
                while (j >= 0 && numeros[j] > chave)
                {
                    numeros[j + 1] = numeros[j];
                    j--;
                    await Redesenhar(i, j);
                }
                numeros[j + 1] = chave;
            }
        }

        private async Task ShellSort()
        {
            for (int gap = numeros.Count / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < numeros.Count; i++)
                {
                    int temp = numeros[i];
                    int j;
                    for (j = i; j >= gap && numeros[j - gap] > temp; j -= gap)
                    {
                        numeros[j] = numeros[j - gap];
                        await Redesenhar(i, j);
                    }
                    numeros[j] = temp;
                }
            }
        }

        private async Task QuickSort(int baixo, int alto)
        {
            if (baixo < alto)
            {
                int p = await Particao(baixo, alto);
                await QuickSort(baixo, p - 1);
                await QuickSort(p + 1, alto);
            }
        }

        private async Task<int> Particao(int baixo, int alto)
        {
            int pivo = numeros[alto];
            int i = (baixo - 1);
            for (int j = baixo; j < alto; j++)
            {
                if (numeros[j] < pivo)
                {
                    i++;
                    int temp = numeros[i];
                    numeros[i] = numeros[j];
                    numeros[j] = temp;
                }
                await Redesenhar(j, alto);
            }
            int t2 = numeros[i + 1];
            numeros[i + 1] = numeros[alto];
            numeros[alto] = t2;
            return i + 1;
        }

        private async Task HeapSort()
        {
            int n = numeros.Count;
            for (int i = n / 2 - 1; i >= 0; i--) await Heapify(n, i);
            for (int i = n - 1; i > 0; i--)
            {
                int temp = numeros[0];
                numeros[0] = numeros[i];
                numeros[i] = temp;
                await Redesenhar(i, 0);
                await Heapify(i, 0);
            }
        }

        private async Task Heapify(int n, int i)
        {
            int maior = i;
            int esq = 2 * i + 1;
            int dir = 2 * i + 2;
            if (esq < n && numeros[esq] > numeros[maior]) maior = esq;
            if (dir < n && numeros[dir] > numeros[maior]) maior = dir;
            if (maior != i)
            {
                int swap = numeros[i];
                numeros[i] = numeros[maior];
                numeros[maior] = swap;
                await Redesenhar(i, maior);
                await Heapify(n, maior);
            }
        }
        #endregion
    }
}