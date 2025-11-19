using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace FluentButton
{
    public partial class FrmMain : Form
    {
        private Panel? pnlMenu;

        public FrmMain()
        {
            InitializeComponent();
            InitializeLayout();
            LoadMenuButtons();
        }

            private void InitializeLayout()
            {
                this.Text = "FluentButton 메인화면";
                this.Size = new Size(1000, 700);

                pnlMenu = new Panel
                {
                    Dock = DockStyle.Left,
                    Width = 200,
                    BackColor = Color.FromArgb(180, 200, 240),
                    AutoScroll = true
                };
                this.Controls.Add(pnlMenu);
            }

        private void LoadMenuButtons()
        {
            var menus = DbHelper.GetMenuList();
            var topMenus = menus.Where(m => m.ParentID == null).OrderBy(m => m.MenuOrder).ToList();

            int topPos = 10;
            foreach (var top in topMenus)
            {
                Button btnMain = new()
                {
                    Text = top.MenuName,
                    Tag = top,
                    Location = new Point(10, topPos),
                    Width = 160,
                    Height = 40,
                    BackColor = Color.LightSteelBlue,
                    FlatStyle = FlatStyle.Flat
                };
                btnMain.Click += BtnMain_Click;
                pnlMenu.Controls.Add(btnMain);
                topPos += btnMain.Height + 5;

                // 하위 메뉴 추가용 Panel
                FlowLayoutPanel pnlSub = new()
                {
                    Dock = DockStyle.None,
                    Location = new Point(20, topPos),
                    AutoSize = true,
                    FlowDirection = FlowDirection.TopDown,
                    Visible = false
                };

                var subMenus = menus.Where(m => m.ParentID == top.MenuID).OrderBy(m => m.MenuOrder).ToList();
                foreach (var sub in subMenus)
                {
                    Button btnSub = new()
                    {
                        Text = "  ↳ " + sub.MenuName,
                        Tag = sub,
                        Width = 150,
                        Height = 35,
                        BackColor = Color.AliceBlue,
                        FlatStyle = FlatStyle.Flat
                    };
                    btnSub.Click += BtnSub_Click;
                    pnlSub.Controls.Add(btnSub);
                }

                pnlMenu.Controls.Add(pnlSub);
            }
        }

        private void BtnMain_Click(object? sender, EventArgs e)
        {
            if (sender is not Button clicked) return;

            // 클릭한 메뉴 아래의 FlowLayoutPanel 찾아서 토글
            int index = pnlMenu.Controls.GetChildIndex(clicked);
            if (index < pnlMenu.Controls.Count - 1 && pnlMenu.Controls[index + 1] is FlowLayoutPanel subPanel)
                subPanel.Visible = !subPanel.Visible;


        }

        private void BtnSub_Click(object? sender, EventArgs e)
        {
            var sub = (sender as Button).Tag as MenuModel;
            MessageBox.Show($"폼 열기: {sub.FormName}", "메뉴 클릭");
        }

        /// <summary>
        /// 패널 확장/축소 애니메이션
        /// </summary>
        private async void AnimatePanelHeight(FlowLayoutPanel panel, bool expand)
        {
            int step = 10;
            int targetHeight = expand ? panel.Controls.Count * 35 : 0;

            if (expand)
            {
                for (int h = 0; h <= targetHeight; h += step)
                {
                    panel.Height = h;
                    await Task.Delay(5);
                }
            }
            else
            {
                for (int h = panel.Height; h >= 0; h -= step)
                {
                    panel.Height = h;
                    await Task.Delay(5);
                }
                panel.Visible = false;
            }
        }
    }
}
