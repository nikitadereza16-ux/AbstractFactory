namespace Програм_інженер_5
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            button2 = new Button();
            button3 = new Button();
            textBox3 = new TextBox();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            regexToolStripMenuItem = new ToolStripMenuItem();
            nameSurnameToolStripMenuItem = new ToolStripMenuItem();
            keywordsToolStripMenuItem = new ToolStripMenuItem();
            intConstToolStripMenuItem = new ToolStripMenuItem();
            textToolStripMenuItem = new ToolStripMenuItem();
            longestWordsToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            labelFind = new Label();
            textBoxFind = new TextBox();
            labelReplace = new Label();
            textBoxReplace = new TextBox();
            buttonReplace = new Button();
            labelNews = new Label();
            numericUpDownNews = new NumericUpDown();
            buttonLoadNews = new Button();
            label1 = new Label();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownNews).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(168, 40);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(384, 31);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(167, 122);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ScrollBars = ScrollBars.Vertical;
            textBox2.Size = new Size(385, 390);
            textBox2.TabIndex = 2;
            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "All files|*.*";
            openFileDialog1.FileOk += openFileDialog1_FileOk;
            // 
            // button2
            // 
            button2.Location = new Point(604, 40);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(111, 29);
            button2.TabIndex = 3;
            button2.Text = "Статистика";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(722, 40);
            button3.Margin = new Padding(3, 4, 3, 4);
            button3.Name = "button3";
            button3.Size = new Size(104, 29);
            button3.TabIndex = 4;
            button3.Text = "Очистити";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(606, 122);
            textBox3.Margin = new Padding(3, 4, 3, 4);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.ScrollBars = ScrollBars.Vertical;
            textBox3.Size = new Size(221, 390);
            textBox3.TabIndex = 5;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, regexToolStripMenuItem, textToolStripMenuItem, aboutToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.Size = new Size(889, 33);
            menuStrip1.TabIndex = 10;
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(69, 29);
            fileToolStripMenuItem.Text = "Файл";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(185, 34);
            openToolStripMenuItem.Text = "Відкрити";
            openToolStripMenuItem.Click += button1_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(185, 34);
            exitToolStripMenuItem.Text = "Вихід";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // regexToolStripMenuItem
            // 
            regexToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nameSurnameToolStripMenuItem, keywordsToolStripMenuItem, intConstToolStripMenuItem });
            regexToolStripMenuItem.Name = "regexToolStripMenuItem";
            regexToolStripMenuItem.Size = new Size(169, 29);
            regexToolStripMenuItem.Text = "Регулярні вирази";
            // 
            // nameSurnameToolStripMenuItem
            // 
            nameSurnameToolStripMenuItem.Name = "nameSurnameToolStripMenuItem";
            nameSurnameToolStripMenuItem.Size = new Size(304, 34);
            nameSurnameToolStripMenuItem.Text = "Ім'я та прізвище";
            nameSurnameToolStripMenuItem.Click += nameSurnameToolStripMenuItem_Click;
            // 
            // keywordsToolStripMenuItem
            // 
            keywordsToolStripMenuItem.Name = "keywordsToolStripMenuItem";
            keywordsToolStripMenuItem.Size = new Size(304, 34);
            keywordsToolStripMenuItem.Text = "Ключові слова C#";
            keywordsToolStripMenuItem.Click += keywordsToolStripMenuItem_Click;
            // 
            // intConstToolStripMenuItem
            // 
            intConstToolStripMenuItem.Name = "intConstToolStripMenuItem";
            intConstToolStripMenuItem.Size = new Size(304, 34);
            intConstToolStripMenuItem.Text = "Цілі константи в лапках";
            intConstToolStripMenuItem.Click += intConstToolStripMenuItem_Click;
            // 
            // textToolStripMenuItem
            // 
            textToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { longestWordsToolStripMenuItem });
            textToolStripMenuItem.Name = "textToolStripMenuItem";
            textToolStripMenuItem.Size = new Size(70, 29);
            textToolStripMenuItem.Text = "Текст";
            // 
            // longestWordsToolStripMenuItem
            // 
            longestWordsToolStripMenuItem.Name = "longestWordsToolStripMenuItem";
            longestWordsToolStripMenuItem.Size = new Size(267, 34);
            longestWordsToolStripMenuItem.Text = "10 найдовших слів";
            longestWordsToolStripMenuItem.Click += longestWordsToolStripMenuItem_Click;
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(16, 29);
            // 
            // labelFind
            // 
            labelFind.AutoSize = true;
            labelFind.Location = new Point(13, 85);
            labelFind.Name = "labelFind";
            labelFind.Size = new Size(72, 25);
            labelFind.TabIndex = 6;
            labelFind.Text = "Знайти:";
            // 
            // textBoxFind
            // 
            textBoxFind.Location = new Point(78, 81);
            textBoxFind.Margin = new Padding(3, 4, 3, 4);
            textBoxFind.Name = "textBoxFind";
            textBoxFind.Size = new Size(155, 31);
            textBoxFind.TabIndex = 7;
            // 
            // labelReplace
            // 
            labelReplace.AutoSize = true;
            labelReplace.Location = new Point(244, 85);
            labelReplace.Name = "labelReplace";
            labelReplace.Size = new Size(113, 25);
            labelReplace.TabIndex = 8;
            labelReplace.Text = "Замінити на:";
            // 
            // textBoxReplace
            // 
            textBoxReplace.Location = new Point(363, 83);
            textBoxReplace.Margin = new Padding(3, 4, 3, 4);
            textBoxReplace.Name = "textBoxReplace";
            textBoxReplace.Size = new Size(155, 31);
            textBoxReplace.TabIndex = 9;
            // 
            // buttonReplace
            // 
            buttonReplace.Location = new Point(538, 85);
            buttonReplace.Margin = new Padding(3, 4, 3, 4);
            buttonReplace.Name = "buttonReplace";
            buttonReplace.Size = new Size(100, 29);
            buttonReplace.TabIndex = 11;
            buttonReplace.Text = "Замінити";
            buttonReplace.UseVisualStyleBackColor = true;
            buttonReplace.Click += buttonReplace_Click;
            // 
            // labelNews
            // 
            labelNews.AutoSize = true;
            labelNews.Location = new Point(13, 535);
            labelNews.Name = "labelNews";
            labelNews.Size = new Size(141, 25);
            labelNews.TabIndex = 12;
            labelNews.Text = "Кількість новин:";
            // 
            // numericUpDownNews
            // 
            numericUpDownNews.Location = new Point(167, 530);
            numericUpDownNews.Margin = new Padding(3, 4, 3, 4);
            numericUpDownNews.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownNews.Name = "numericUpDownNews";
            numericUpDownNews.Size = new Size(78, 31);
            numericUpDownNews.TabIndex = 13;
            numericUpDownNews.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // buttonLoadNews
            // 
            buttonLoadNews.Location = new Point(261, 528);
            buttonLoadNews.Margin = new Padding(3, 4, 3, 4);
            buttonLoadNews.Name = "buttonLoadNews";
            buttonLoadNews.Size = new Size(222, 34);
            buttonLoadNews.TabIndex = 14;
            buttonLoadNews.Text = "Завантажити новини ЗНУ";
            buttonLoadNews.UseVisualStyleBackColor = true;
            buttonLoadNews.Click += buttonLoadNews_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 565);
            label1.Name = "label1";
            label1.Size = new Size(182, 25);
            label1.TabIndex = 16;
            label1.Text = "Макимум 100 новин";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(889, 612);
            Controls.Add(label1);
            Controls.Add(buttonLoadNews);
            Controls.Add(numericUpDownNews);
            Controls.Add(labelNews);
            Controls.Add(buttonReplace);
            Controls.Add(textBoxReplace);
            Controls.Add(labelReplace);
            Controls.Add(textBoxFind);
            Controls.Add(labelFind);
            Controls.Add(textBox3);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Лабораторна робота 5";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownNews).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox textBox3;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem regexToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nameSurnameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem keywordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem intConstToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem textToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem longestWordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;

        private System.Windows.Forms.Label labelFind;
        private System.Windows.Forms.TextBox textBoxFind;
        private System.Windows.Forms.Label labelReplace;
        private System.Windows.Forms.TextBox textBoxReplace;
        private System.Windows.Forms.Button buttonReplace;

        private System.Windows.Forms.Label labelNews;
        private System.Windows.Forms.NumericUpDown numericUpDownNews;
        private System.Windows.Forms.Button buttonLoadNews;
        private Label label1;
    }
}

