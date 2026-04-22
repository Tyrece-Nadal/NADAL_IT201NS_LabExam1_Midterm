using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NADAL_IT201NS_LabExam1_Midterm
{
    partial class OrderingPOS_Admin
    {
        private IContainer components;
        private Label labelTitle;

        private void InitializeComponent()
        {
            this.components = new Container();
            this.labelTitle = new Label();

            
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.labelTitle.Location = new Point(16, 16);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new Size(140, 21);
            this.labelTitle.Text = "Ordering POS";

            
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(640, 420);
            this.Controls.Add(this.labelTitle);
            this.Name = "OrderingPOS_Admin";
            this.Text = "4Jee POS Ordering";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}