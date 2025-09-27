using System.Reflection.Emit;
using System.Security.Policy;
using System.Windows.Forms;
using Microsoft.VisualBasic.Devices;
using static System.Formats.Asn1.AsnWriter;

namespace s1131713
{
    public partial class Form1 : Form
    {
        private HashSet<Keys> keysPressed = new HashSet<Keys>();
        private System.Windows.Forms.Timer moveTimer;
        int dummyIron;
        int dummyWood;
        int dummyCoal;
        // 變數初始化 ProgressBar和PictureBox的集合
        public Form1()
        {
            InitializeComponent();
            labelYes.MouseEnter += labelFurnaceItem_MouseEnter;
            labelNo.MouseEnter += labelFurnaceItem_MouseEnter;
            labelYes.MouseLeave += labelFurnaceItem_MouseLeave;
            labelNo.MouseLeave += labelFurnaceItem_MouseLeave;
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
            moveTimer = new System.Windows.Forms.Timer();
            moveTimer.Interval = 16; // 約等於 60FPS
            moveTimer.Tick += timerPersonMove_Tick;
            moveTimer.Start();
            dummyIron = ironOres;
            dummyWood = woods;
            dummyCoal = coals;

            WoodProgressBars.Add(progressBarWood0);
            WoodProgressBars.Add(progressBarWood1);
            WoodProgressBars.Add(progressBarWood2);

            WoodPictureBoxes.Add(pictureBoxWood0);
            WoodPictureBoxes.Add(pictureBoxWood1);
            WoodPictureBoxes.Add(pictureBoxWood2);

            StoneProgressBars.Add(progressBarStone0);
            StoneProgressBars.Add(progressBarStone1);
            StoneProgressBars.Add(progressBarStone2);

            StonePictureBoxes.Add(pictureBoxStone0);
            StonePictureBoxes.Add(pictureBoxStone1);
            StonePictureBoxes.Add(pictureBoxStone2);

            IronProgressBars.Add(progressBarIron0);
            IronProgressBars.Add(progressBarIron1);
            IronProgressBars.Add(progressBarIron2);

            IronPictureBoxes.Add(pictureBoxIron0);
            IronPictureBoxes.Add(pictureBoxIron1);
            IronPictureBoxes.Add(pictureBoxIron2);

            CoalProgressBars.Add(progressBarCoal0);
            CoalProgressBars.Add(progressBarCoal1);

            CoalPictureBoxes.Add(pictureBoxCoal0);
            CoalPictureBoxes.Add(pictureBoxCoal1);

            DiamondProgressBars.Add(progressBarDiamond0);
            DiamondProgressBars.Add(progressBarDiamond1);

            DiamondPictureBoxes.Add(pictureBoxDiamond0);
            DiamondPictureBoxes.Add(pictureBoxDiamond1);

            ObProgressBars.Add(progressBarObsidian0);
            ObProgressBars.Add(progressBarObsidian1);

            ObPictureBoxes.Add(pictureBoxObsidian0);
            ObPictureBoxes.Add(pictureBoxObsidian1);


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "s1131713";
            panelFurnaceUI.Visible = false;
            panelFurnaceUI.Location = new System.Drawing.Point(343, 39);
            labelDialog.Visible = false;
            labelBlackBackground.Visible = false;
            labelDialog.Text = "";
            buttonStartGame.Location = new System.Drawing.Point(478, 271);
            this.Size = new System.Drawing.Size(1243, 689);
            labelStageName.Visible = false;
            pictureBoxArrow.Visible = false;
            labelStageNumber.Visible = false;
            pictureBoxPerson.BackColor = Color.White;
            pictureBoxScene.Location = new System.Drawing.Point(-2, -5);
            pictureBoxArrow.Location = new System.Drawing.Point(790, 567);
            labelDialog.Location = new System.Drawing.Point(422, 456);

            //=====================測試=====================
            pictureBoxPerson.Image = Image.FromFile("steve.png");
            pictureBoxPerson.Visible = true;
            pictureBoxPerson.Location = new System.Drawing.Point(466, 308);
            pictureBoxPerson.BringToFront();
            stage = 3;

        }

        private void buttonStartGame_Click(object sender, EventArgs e)
        {

            //開始按鈕撥放進關動畫 定位進關物件
            buttonStartGame.Visible = false;
            labelBlackBackground.Location = new System.Drawing.Point(0, 0);
            labelStageNumber.Location = new System.Drawing.Point(464, 159);
            labelStageName.Location = new System.Drawing.Point(448, 262);
            timerShowStage.Interval = 1000;
            timerShowStage.Enabled = true;
        }

        int se = 1;
        int stage = 1;
        private void timerShowStage_Tick(object sender, EventArgs e)
        {

            //進入關卡動畫顯示
            if (se == 1)
            {
                labelBlackBackground.Visible = true;
                se++;
            }
            else if (se == 2)
            {
                labelStageNumber.Visible = true;
                se++;
            }
            else if (se == 3)
            {
                labelStageName.Visible = true;
                se++;
            }
            else
            {
                se = 1;
                labelBlackBackground.Visible = false;
                labelStageNumber.Visible = false;
                labelStageName.Visible = false;
                timerShowStage.Enabled = false;
                if (stage == 1)
                {
                    LoadStage_1();
                    stage++;
                }
                else if (stage == 2)
                {
                    LoadStage_2();
                    stage++;
                }
            }
        }

        int coins = 0;
        private void LoadStage_1()
        {
            //定位第一關物件
            pictureBoxRoad.Visible = true;
            pictureBoxRoad.Location = new System.Drawing.Point(-4, 232);
            pictureBoxGrass1.Visible = true;
            pictureBoxGrass1.Location = new System.Drawing.Point(-4, 3);
            pictureBoxGrass2.Visible = true;
            pictureBoxGrass2.Location = new System.Drawing.Point(523, 3);
            pictureBoxGrass3.Visible = true;
            pictureBoxGrass3.Location = new System.Drawing.Point(1046, 3);
            pictureBoxGrass4.Visible = true;
            pictureBoxGrass4.Location = new System.Drawing.Point(-4, 427);
            pictureBoxGrass5.Visible = true;
            pictureBoxGrass5.Location = new System.Drawing.Point(523, 427);
            pictureBoxGrass6.Visible = true;
            pictureBoxGrass6.Location = new System.Drawing.Point(1046, 427);
            labelDialog.Location = new System.Drawing.Point(422, 456);
            pictureBoxArrow.Location = new System.Drawing.Point(790, 567);
            pictureBoxGuy.Visible = true;
            pictureBoxGuy.Location = new System.Drawing.Point(94, 232);
            pictureBoxCoin1.Visible = true;
            pictureBoxCoin1.Location = new System.Drawing.Point(444, 92);
            pictureBoxCoin2.Visible = true;
            pictureBoxCoin2.Location = new System.Drawing.Point(383, 322);
            pictureBoxCoin3.Visible = true;
            pictureBoxCoin3.Location = new System.Drawing.Point(1125, 322);
            labelHint.Visible = true;
            labelHint.Location = new System.Drawing.Point(994, 80);
            pictureBox711.Visible = false;
            pictureBox711.Location = new System.Drawing.Point(132, 32);
            labelCoins.Visible = true;
            labelCoins.Location = new System.Drawing.Point(915, 540);
            pictureBoxKey.Visible = false;
            pictureBoxKey.Location = new System.Drawing.Point(194, 335);
            pictureBoxTrap.Visible = false;
            pictureBoxTrap.Location = new System.Drawing.Point(547, 272);
            pictureBoxDoor.Visible = false;
            pictureBoxDoor.Location = new System.Drawing.Point(194, 456);
            labelYes.Visible = false;
            labelYes.Location = new System.Drawing.Point(510, 260);
            labelNo.Visible = false;
            labelNo.Location = new System.Drawing.Point(510, 335);
            labelOMG.Visible = false;
            labelOMG.Location = new System.Drawing.Point(682, 128);
            pictureBoxDialog.Visible = false;
            pictureBoxDialog.Location = new System.Drawing.Point(600, 59);
            pictureBoxPerson.Visible = true;
            pictureBoxPerson.Image = Image.FromFile("person.png");
            pictureBoxPerson.Location = new System.Drawing.Point(846, 146);
            have_key = false;
            animation_finishing = false;
            dateTimePicker1.Visible = true;
            dateTimePicker1.Location = new System.Drawing.Point(1026, 32);
            day = 0;
            coins = 0;
            coin1_picked = false;
            coin2_picked = false;
            coin3_picked = false;
            haveShovel = false;
            pictureBoxGuy.BringToFront();
            dateTimePicker1.BringToFront();
            pictureBox711.BringToFront();
            pictureBoxDoor.BringToFront();
            pictureBoxKey.BringToFront();
            pictureBoxPerson.BringToFront();
        }
        bool main = true;
        bool nether = false;
        bool end = false;
        private void LoadStage_2()
        {

            //第二關物件初始化
            pictureBoxScene.Visible = true;
            pictureBoxPerson.Visible = true;
            pictureBoxPerson.Image = Image.FromFile("steve.png");
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // hash set儲存按下的按鈕
            keysPressed.Add(e.KeyCode);
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            // hash set移除 對應後面keyPressed contains
            keysPressed.Remove(e.KeyCode);
        }

        bool coin1_picked = false;
        bool coin2_picked = false;
        bool coin3_picked = false;
        int scene = 0;
        int step = 7;
        private void timerPersonMove_Tick(object sender, EventArgs e)
        {
            if (stage != 3)
            {
                step = 7;
            }
            else
            {
                step = 12;
            }
            int dx = 0, dy = 0;


            //keypressed裡面有某個key就移動角色(但是斜著移動速度快1.4倍)
            if (keysPressed.Contains(Keys.W)) dy -= step;
            if (keysPressed.Contains(Keys.S)) dy += step;
            if (keysPressed.Contains(Keys.A)) dx -= step;
            if (keysPressed.Contains(Keys.D)) dx += step;

            pictureBoxPerson.Left += dx;
            pictureBoxPerson.Top += dy;

            if (scene == 0 && pictureBoxPerson.Bounds.IntersectsWith(pictureBoxNetherPortal.Bounds) && have_nether)
            {
                timerNetherPortal.Interval = 2000;
                timerNetherPortal.Enabled = true;
            }
            else if (scene == 4 && pictureBoxPerson.Bounds.IntersectsWith(pictureBoxNetherPortal.Bounds) && have_nether)
            {
                timerNetherPortal.Interval = 2000;
                timerNetherPortal.Enabled = true;
            }
            if (pictureBoxPerson.Bounds.IntersectsWith(pictureBoxCoin1.Bounds) && !coin1_picked)
            {
                pictureBoxCoin1.Visible = false;
                coins++;
                coin1_picked = true;
                labelCoins.Text = $"金幣： {coins}";
            }
            if (pictureBoxPerson.Bounds.IntersectsWith(pictureBoxCoin2.Bounds) && !coin2_picked)
            {
                pictureBoxCoin2.Visible = false;
                coins++;
                coin2_picked = true;
                labelCoins.Text = $"金幣： {coins}";
            }
            if (pictureBoxPerson.Bounds.IntersectsWith(pictureBoxCoin3.Bounds) && !coin3_picked)
            {
                pictureBoxCoin3.Visible = false;
                coins++;
                coin3_picked = true;
                labelCoins.Text = $"金幣： {coins}";
            }

            if (pictureBoxPerson.Bounds.IntersectsWith(pictureBoxBlaze.Bounds) && fightingBlaze)
            {
                PlayerHP -= 5;
                labelPlayerHP.Text = "Player HP: " + PlayerHP.ToString();
                if (PlayerHP <= 0)
                {
                    LoadStage_2();
                }
            }

            
            if (pictureBoxPerson.Bounds.IntersectsWith(labelAttack0.Bounds) && labelAttack0.BackColor == Color.Red && fightingBlaze && labelAttack0.Visible)
            {
                PlayerHP -= 7;
                labelPlayerHP.Text = "Player HP: " + PlayerHP.ToString();
                if (PlayerHP <= 0)
                {
                    LoadStage_2();
                }
            }
            //檢測烈焰人的模式&玩家扣血機制
            if (pictureBoxPerson.Bounds.IntersectsWith(labelAttack1.Bounds) && labelAttack1.BackColor == Color.Red && fightingBlaze && labelAttack1.Visible)
            {
                PlayerHP -= 7;
                labelPlayerHP.Text = "Player HP: " + PlayerHP.ToString();
                if (PlayerHP <= 0)
                {
                    LoadStage_2();
                }
            }
            if (pictureBoxPerson.Bounds.IntersectsWith(labelAttack2.Bounds) && labelAttack2.BackColor == Color.Red && fightingBlaze && labelAttack2.Visible)
            {
                PlayerHP -= 7;
                labelPlayerHP.Text = "Player HP: " + PlayerHP.ToString();
                if (PlayerHP <= 0)
                {
                    LoadStage_2();
                }
            }

            //檢測是否達成通關條件
            if (pictureBoxPerson.Bounds.IntersectsWith(pictureBoxPortal.Bounds) && end_portal_open)
            {
                labelTheEnd.Visible = true;
                labelTheEnd.BringToFront();
            }

            if (blazeMode == 1)
            {
                pictureBoxBlaze.Cursor = Cursors.Default;
            }

            if (stage == 3 && pictureBoxPerson.Left > this.Width && main) //到右邊界切換場景 主世界
            {
                if (scene == 0)
                {
                    scene = 1;
                    pictureBoxScene.Image = Image.FromFile("main2.png");
                    pictureBoxPerson.Left = 0 - pictureBoxPerson.Width;
                    main_scene_changed();
                }
                else if (scene == 1)
                {
                    scene = 2;
                    pictureBoxScene.Image = Image.FromFile("main3.jpg");
                    pictureBoxPerson.Left = 0 - pictureBoxPerson.Width;
                    main_scene_changed();
                }
                else if (scene == 2)
                {
                    scene = 0;
                    pictureBoxScene.Image = Image.FromFile("main1.jpg");
                    pictureBoxPerson.Left = 0 - pictureBoxPerson.Width;
                    main_scene_changed();
                }
            }
            if (stage == 3 && pictureBoxPerson.Left < 0 - pictureBoxPerson.Width && main) //到左邊界切換場景 主世界
            {
                if (scene == 0)
                {
                    scene = 2;
                    pictureBoxScene.Image = Image.FromFile("main3.jpg");
                    pictureBoxPerson.Left = this.Width;
                    main_scene_changed();
                }
                else if (scene == 1)
                {
                    scene = 0;
                    pictureBoxScene.Image = Image.FromFile("main1.jpg");
                    pictureBoxPerson.Left = this.Width;
                    main_scene_changed();
                }
                else if (scene == 2)
                {
                    scene = 1;
                    pictureBoxScene.Image = Image.FromFile("main2.png");
                    pictureBoxPerson.Left = this.Width;
                    main_scene_changed();
                }
            }

            if (stage == 3 && pictureBoxPerson.Left > this.Width && nether) //到右邊界切換場景 地獄
            {
                if (scene == 4)
                {
                    scene = 5;
                    pictureBoxPerson.Left = 0 - pictureBoxPerson.Width;
                    main_scene_changed();
                }
                else if (scene == 3)
                {
                    scene = 4;
                    pictureBoxPerson.Left = 0 - pictureBoxPerson.Width;
                    main_scene_changed();
                }
                else if (scene == 5)
                {
                    scene = 3;
                    pictureBoxPerson.Left = 0 - pictureBoxPerson.Width;
                    main_scene_changed();
                }
            }
            if (stage == 3 && pictureBoxPerson.Left < 0 - pictureBoxPerson.Width && nether) //到左邊界切換場景 地獄
            {
                if (scene == 3)
                {
                    scene = 5;
                    pictureBoxPerson.Left = this.Width;
                    main_scene_changed();
                }
                else if (scene == 4)
                {
                    scene = 3;
                    pictureBoxPerson.Left = this.Width;
                    main_scene_changed();
                }
                else if (scene == 5)
                {
                    scene = 4;
                    pictureBoxPerson.Left = this.Width;
                    main_scene_changed();
                }
            }
        }

        bool have_furnace = false;
        bool have_end = false;
        bool have_nether = false;
        bool fightingBlaze = true;
        int PlayerHP = 1000;
        int BlazeHP = 1000;
        int blazeMode = 1;
        private void main_scene_changed()
        {

            //根據scene判斷要顯示的物件
            if (scene == 0)
            {
                if (have_furnace)
                {
                    pictureBoxFurnace.Visible = true;
                }
                if (have_nether)
                {
                    pictureBoxNetherPortal.Visible = true;
                }
                pictureBoxWood0.Visible = true;
                pictureBoxWood1.Visible = true;
                pictureBoxWood2.Visible = true;
                pictureBoxCraftingTable.Visible = true;
                pictureBoxFrame1.Visible = false;
                pictureBoxFrame2.Visible = false;
                pictureBoxFrame3.Visible = false;
                pictureBoxFrame4.Visible = false;
                pictureBoxFrame5.Visible = false;
                pictureBoxFrame6.Visible = false;
                pictureBoxFrame7.Visible = false;
                pictureBoxFrame8.Visible = false;
                pictureBoxFrame9.Visible = false;
                pictureBoxFrame10.Visible = false;
                pictureBoxFrame11.Visible = false;
                pictureBoxFrame12.Visible = false;

                pictureBoxPortal.Visible = false;

                pictureBoxObsidian0.Visible = false;
                pictureBoxObsidian1.Visible = false;
                pictureBoxDiamond0.Visible = false;
                pictureBoxDiamond1.Visible = false;
                pictureBoxStone0.Visible = false;
                pictureBoxStone1.Visible = false;
                pictureBoxStone2.Visible = false;
                pictureBoxIron0.Visible = false;
                pictureBoxIron1.Visible = false;
                pictureBoxIron2.Visible = false;
                pictureBoxCoal0.Visible = false;
                pictureBoxCoal1.Visible = false;

                panelFurnaceUI.Visible = false;
                panelCraft.Visible = false;
                pictureBoxScene.Image = Image.FromFile("main1.jpg");

            }
            else if (scene == 1)
            {
                pictureBoxFurnace.Visible = false;
                pictureBoxNetherPortal.Visible = false;

                pictureBoxWood0.Visible = false;
                pictureBoxWood1.Visible = false;
                pictureBoxWood2.Visible = false;
                pictureBoxCraftingTable.Visible = false;
                pictureBoxFrame1.Visible = true;
                pictureBoxFrame2.Visible = true;
                pictureBoxFrame3.Visible = true;
                pictureBoxFrame4.Visible = true;
                pictureBoxFrame5.Visible = true;
                pictureBoxFrame6.Visible = true;
                pictureBoxFrame7.Visible = true;
                pictureBoxFrame8.Visible = true;
                pictureBoxFrame9.Visible = true;
                pictureBoxFrame10.Visible = true;
                pictureBoxFrame11.Visible = true;
                pictureBoxFrame12.Visible = true;
                if (have_end)
                {
                    pictureBoxPortal.Visible = true;
                }

                pictureBoxObsidian0.Visible = true;
                pictureBoxObsidian1.Visible = true;
                pictureBoxDiamond0.Visible = true;
                pictureBoxDiamond1.Visible = true;
                pictureBoxStone0.Visible = false;
                pictureBoxStone1.Visible = false;
                pictureBoxStone2.Visible = false;
                pictureBoxIron0.Visible = false;
                pictureBoxIron1.Visible = false;
                pictureBoxIron2.Visible = false;
                pictureBoxCoal0.Visible = false;
                pictureBoxCoal1.Visible = false;

                panelFurnaceUI.Visible = false;
                panelCraft.Visible = false;
            }
            else if (scene == 2)
            {
                pictureBoxFurnace.Visible = false;
                pictureBoxNetherPortal.Visible = false;

                pictureBoxWood0.Visible = false;
                pictureBoxWood1.Visible = false;
                pictureBoxWood2.Visible = false;
                pictureBoxCraftingTable.Visible = false;
                pictureBoxFrame1.Visible = false;
                pictureBoxFrame2.Visible = false;
                pictureBoxFrame3.Visible = false;
                pictureBoxFrame4.Visible = false;
                pictureBoxFrame5.Visible = false;
                pictureBoxFrame6.Visible = false;
                pictureBoxFrame7.Visible = false;
                pictureBoxFrame8.Visible = false;
                pictureBoxFrame9.Visible = false;
                pictureBoxFrame10.Visible = false;
                pictureBoxFrame11.Visible = false;
                pictureBoxFrame12.Visible = false;

                pictureBoxPortal.Visible = false;

                pictureBoxObsidian0.Visible = false;
                pictureBoxObsidian1.Visible = false;
                pictureBoxDiamond0.Visible = false;
                pictureBoxDiamond1.Visible = false;
                pictureBoxStone0.Visible = true;
                pictureBoxStone1.Visible = true;
                pictureBoxStone2.Visible = true;
                pictureBoxIron0.Visible = true;
                pictureBoxIron1.Visible = true;
                pictureBoxIron2.Visible = true;
                pictureBoxCoal0.Visible = true;
                pictureBoxCoal1.Visible = true;

                panelFurnaceUI.Visible = false;
                panelCraft.Visible = false;
            }

            else if (scene == 4) //預設進入地域的scene數值 往左走堡壘
            {
                timerBlazeMode.Enabled = false;
                pictureBoxFurnace.Visible = false;
                pictureBoxWood0.Visible = false;
                pictureBoxWood1.Visible = false;
                pictureBoxWood2.Visible = false;
                pictureBoxCraftingTable.Visible = false;
                panelFurnaceUI.Visible = false;
                panelCraft.Visible = false;
                pictureBoxNetherPortal.Visible = true;
                fightingBlaze = false;
                pictureBoxBlaze.Visible = false;
                labelAttack0.Visible = false;
                labelAttack1.Visible = false;
                labelAttack2.Visible = false;
                labelBlazeHP.Visible = false;
                labelPlayerHP.Visible = false;
                timerBlazeAttack.Enabled = false;
                BlazeHP = 1000;
                PlayerHP = 1000;
                labelPlayerHP.Text = "Player HP: " + PlayerHP.ToString();
                labelBlazeHP.Text = "Blaze HP: " + BlazeHP.ToString();
                pictureBoxScene.Image = Image.FromFile("nether1.jpg");
            }

            else if (scene == 3) //堡壘 顯示血量和blaze
            {
                timerBlazeAttack.Enabled = true;
                labelBlazeHP.Visible = true;
                labelPlayerHP.Visible = true;
                fightingBlaze = true;
                pictureBoxBlaze.Visible = true;
                timerBlazeMode.Interval = 5000;
                blazeMode = 1;
                timerBlazeMode.Enabled = true;
                labelAttack0.BringToFront();
                labelAttack1.BringToFront();
                labelAttack2.BringToFront();
                pictureBoxBlaze.BringToFront();
                pictureBoxNetherPortal.Visible = false;
                pictureBoxScene.Image = Image.FromFile("nether3.jpeg");
            }
            else if (scene == 5)
            {
                timerBlazeAttack.Enabled = false;
                timerBlazeMode.Enabled = false;
                fightingBlaze = false;
                pictureBoxBlaze.Visible = false;
                labelAttack0.Visible = false;
                labelAttack1.Visible = false;
                labelAttack2.Visible = false;
                labelBlazeHP.Visible = false;
                labelPlayerHP.Visible = false;
                pictureBoxNetherPortal.Visible = false;
                pictureBoxScene.Image = Image.FromFile("nether2.png");
            }
        }

        string dummy = "";
        private void 檢查ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            dummy = "一間剛開的便利商店。";
            DisplayDialog();
        }


        //============================================== DIPLAY DIALOG ==========================================
        private void DisplayDialog()
        {
            labelDialog.Text = "";
            labelDialog.Visible = true;
            pictureBoxArrow.Visible = true;
            labelDialog.BringToFront();
            pictureBoxArrow.BringToFront();
            timerShowDialog.Interval = 100;
            timerShowDialog.Enabled = true;

        }

        int i = 0;
        bool finishedDialog = false;

        //讓段落的對話逐字顯示
        private void timerShowDialog_Tick(object sender, EventArgs e)
        {
            if (i < dummy.Length)
            {
                labelDialog.Text += dummy[i];
                i++;
            }
            else
            {
                finishedDialog = true;
                i = 0;
                timerShowDialog.Enabled = false;
                if (animation_finishing)
                {
                    LoadStage_1();
                }
            }
        }

        private void labelDialog_MouseEnter(object sender, EventArgs e)
        {
            labelDialog.Cursor = Cursors.Hand;
        }

        private void labelDialog_MouseLeave(object sender, EventArgs e)
        {
            labelDialog.Cursor = Cursors.Default;
        }

        //點擊dialog的label就會直接顯示全部對話
        private void labelDialog_Click(object sender, EventArgs e)
        {
            if (!finishedDialog)
            {
                labelDialog.Text = dummy;
                finishedDialog = true;
                timerShowDialog.Enabled = false;
                pictureBoxArrow.Visible = true;
                return;
            }

            labelDialog.Text = "";
            labelDialog.Visible = false;
            pictureBoxArrow.Visible = false;
            labelYes.Visible = false;
            labelNo.Visible = false;
            YesNo = false;
        }

        int day = 0;
        DateTime yesterday = DateTime.Now.AddDays(-1);
        DateTime tomorrow = DateTime.Now.AddDays(1);

        //第一關檢測日期選擇器的值改變關卡場景
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value.Date == DateTime.Now.Date)
            {
                day = 0;
                pictureBoxCoin1.Visible = true;
                pictureBoxCoin2.Visible = true;
                pictureBoxCoin3.Visible = true;
                coin1_picked = false;
                coin2_picked = false;
                coin3_picked = false;
                pictureBoxKey.Visible = false;
                pictureBoxDoor.Visible = false;
                pictureBox711.Visible = false;
            }

            else if (dateTimePicker1.Value.Date == yesterday.Date)
            {
                day = -1;
                pictureBox711.Visible = false;
                pictureBoxCoin1.Visible = false;
                pictureBoxCoin2.Visible = false;
                pictureBoxCoin3.Visible = false;
                coin1_picked = true;
                coin2_picked = true;
                coin3_picked = true;
                pictureBoxDoor.Visible = true;
                if (!have_key)
                    pictureBoxKey.Visible = true;
                labelHint.Visible = false;
            }
            else if (dateTimePicker1.Value.Date == tomorrow.Date)
            {
                day = 1;
                pictureBox711.Visible = true;
                pictureBoxCoin1.Visible = false;
                pictureBoxCoin2.Visible = false;
                pictureBoxCoin3.Visible = false;
                coin1_picked = true;
                coin2_picked = true;
                coin3_picked = true;
                pictureBoxDoor.Visible = false;
                pictureBoxKey.Visible = false;
                labelHint.Visible = false;
            }
        }

        private void 檢查ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (have_key)
            {
                dummy = "一條很危險的馬路。";
                DisplayDialog();
            }
            else
            {
                dummy = "一條看起來很危險的馬路。";
                DisplayDialog();
            }
        }

        bool YesNo = false;
        private void 購物ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dummy = "這間商店只有賣一把鏟子，售價十元，要購買嗎?";
            DisplayDialog();
            labelYes.Visible = true;
            labelNo.Visible = true;
            YesNo = true;
        }

        private void 檢查ToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (day == -1)
            {
                dummy = "手上拿著一把鑰匙，很可疑的路人，他說他明天會經過這裡，要我小心一點。";
                DisplayDialog();
            }
            else
            {
                dummy = "在過馬路的路人。";
                DisplayDialog();
            }
        }

        bool haveShovel = false;
        private void 挖陷阱ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (haveShovel)
            {
                if (have_key)
                {
                    dummy = "你已經挖過陷阱了!";
                    DisplayDialog();
                }
                else
                {
                    pictureBoxTrap.Visible = true;
                    Stage1Animation();
                }
            }
            else
            {
                dummy = "我沒有鏟子，無法挖陷阱。";
                DisplayDialog();
            }
        }

        private void Stage1Animation()
        {
            timerStage1Animation.Interval = 16;
            timerStage1Animation.Enabled = true;
        }
        private void labelNo_Click(object sender, EventArgs e)
        {
            labelNo.Visible = false;
            labelYes.Visible = false;
            labelDialog.Visible = false;
            pictureBoxArrow.Visible = false;
            YesNo = false;
        }

        bool have_eye1 = false;
        bool have_eye5 = false;
        private void labelYes_Click(object sender, EventArgs e)
        {

            //根據stage決定被觸發的事件
            if (YesNo && stage == 3)
            {
                labelYes.Visible = false;
                labelNo.Visible = false;
                dummy = "你放置了終界之眼!";
                end_eyes -= 1;
                if (selectFrame == 1)
                {
                    pictureBoxFrame1.Image = Image.FromFile("eyeendframe.png");
                    pictureBoxFrame1.Refresh();
                    have_eye1 = true;
                    check_eye();
                }
                else if (selectFrame == 5)
                {
                    pictureBoxFrame5.Image = Image.FromFile("eyeendframe.png");
                    pictureBoxFrame5.Refresh();
                    have_eye5 = true;
                    check_eye();
                }
                YesNo = false;
                DisplayDialog();
            }
            if (YesNo && stage == 2)
            {
                if (coins >= 10)
                {
                    labelYes.Visible = false;
                    labelNo.Visible = false;
                    dummy = "購買成功!";
                    haveShovel = true;
                    coins -= 10;
                    labelCoins.Text = $"金幣： {coins}";
                    DisplayDialog();
                }
                else
                {
                    labelYes.Visible = false;
                    labelNo.Visible = false;
                    dummy = "金幣不足!";
                    DisplayDialog();
                }
            }
            else
            {
                labelNo.Visible = false;
                labelYes.Visible = false;
            }
        }

        private void timerStage1Animation_Tick(object sender, EventArgs e)
        {
            pictureBoxGuy.BringToFront();
            if (pictureBoxGuy.Left > 580)
            {
                timerStage1Animation.Enabled = false;
                labelOMG.Visible = true;
                pictureBoxDialog.Visible = true;
                timerStage1AnimationDisplayDialog.Interval = 2000;
                timerStage1AnimationDisplayDialog.Enabled = true;
            }
            else
            {
                pictureBoxGuy.Left += 7;
            }
        }

        private void timerStage1AnimationDisplayDialog_Tick(object sender, EventArgs e)
        {
            labelOMG.Visible = false;
            pictureBoxDialog.Visible = false;
            pictureBoxGuy.Image.RotateFlip(RotateFlipType.Rotate180FlipNone);
            pictureBoxGuy.Refresh();
            timerStage1AnimationGuyFall.Interval = 16;
            timerStage1AnimationGuyFall.Enabled = true;
            timerStage1AnimationDisplayDialog.Enabled = false;
        }

        bool have_key = false;
        bool animation_finishing = false;

        //第一關角色掉落陷阱動畫和動畫後結果的決定
        private void timerStage1AnimationGuyFall_Tick(object sender, EventArgs e)
        {
            if (pictureBoxGuy.Top > 900)
            {
                pictureBoxGuy.Visible = false;
                labelOMG.Visible = false;
                pictureBoxTrap.Visible = true;
                pictureBoxDialog.Visible = false;
                if (day == 0)
                {
                    have_key = true;
                    dummy = "你獲得了鑰匙!";
                    DisplayDialog();
                }
                else
                {
                    animation_finishing = true;
                    dummy = "你什麼都沒獲得! 關卡重新開始。";
                    pictureBoxGuy.Image.RotateFlip(RotateFlipType.Rotate180FlipNone);
                    pictureBoxGuy.Refresh();
                    DisplayDialog();
                }
                timerStage1AnimationGuyFall.Enabled = false;
            }
            else
                pictureBoxGuy.Top += 7;
        }

        private void 檢查ToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            if (have_key)
            {
                dummy = "這扇門是鎖著的，鑰匙好像在我手上。";
                DisplayDialog();
            }
            else
            {
                dummy = "旁邊的人好像拿著這扇門的鑰匙。";
                DisplayDialog();
            }
        }

        private void 開門ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (have_key)
            {
                labelStageNumber.Text = "Stage 2";
                labelStageName.Text = "RPG";
                pictureBoxGrass1.Visible = false;
                pictureBoxGrass2.Visible = false;
                pictureBoxGrass3.Visible = false;
                pictureBoxGrass4.Visible = false;
                pictureBoxGrass5.Visible = false;
                pictureBoxGrass6.Visible = false;
                pictureBoxDoor.Visible = false;
                pictureBoxPerson.Visible = false;
                pictureBoxTrap.Visible = false;
                labelCoins.Visible = false;
                pictureBoxRoad.Visible = false;
                dateTimePicker1.Visible = false;

                coins = 0;
                timerShowStage.Interval = 1000;
                timerShowStage.Enabled = true;
            }
            else
            {
                dummy = "你沒有鑰匙可以開門。";
                DisplayDialog();
            }
        }

        private void 檢查ToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            dummy = "你真的壞透了";
            DisplayDialog();
        }

        private void 檢查ToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            dummy = "木頭。可以用來合成鎬子和劍，徒手挖就可以獲得。";
            DisplayDialog();
        }

        private void 檢查ToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            dummy = "煤炭礦。需要用木鎬破壞，可以燒鐵。";
            DisplayDialog();
        }

        private void 檢查ToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            dummy = "石頭。可以用來合成鎬子和劍，需要用木鎬破壞。";
            DisplayDialog();
        }

        bool is_MouseDown = true;
        //用List儲存進度條和圖片框 不用每個物件都寫一個事件
        private List<ProgressBar> WoodProgressBars = new List<ProgressBar>();
        private List<PictureBox> WoodPictureBoxes = new List<PictureBox>();

        private List<ProgressBar> StoneProgressBars = new List<ProgressBar>();
        private List<PictureBox> StonePictureBoxes = new List<PictureBox>();
        int woodIndex = 0;
        int stoneIndex = 0;
        private void pictureBoxWood1_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox picBox = (PictureBox)sender;
            if (e.Button == MouseButtons.Left)
            {
                string picBoxName = picBox.Name;
                string picBoxNumber = picBoxName.Substring("pictureBoxWood".Length);
                int picBoxIndex = int.Parse(picBoxNumber);
                woodIndex = picBoxIndex;
                is_MouseDown = true;
                timerWoodBreaking.Interval = 150;
                timerWoodBreaking.Enabled = true;
                WoodProgressBars[woodIndex].Visible = true;
            }
        }

        private void pictureBoxWood1_MouseUp(object sender, MouseEventArgs e)
        {
            PictureBox picBox = (PictureBox)sender;
            if (e.Button == MouseButtons.Left)
            {
                string picBoxName = picBox.Name;
                string picBoxNumber = picBoxName.Substring("pictureBoxWood".Length);
                int picBoxIndex = int.Parse(picBoxNumber);
                woodIndex = picBoxIndex;
                is_MouseDown = false;
                timerWoodBreaking.Enabled = false;
                WoodProgressBars[woodIndex].Value = 0;
                WoodProgressBars[woodIndex].Refresh();
                WoodProgressBars[woodIndex].Visible = false;
            }
        }
        //根據工具等級決定挖掘速度
        private void timerWoodBreaking_Tick(object sender, EventArgs e)
        {
            try
            {
                if (pickaxe_level == 0)
                    WoodProgressBars[woodIndex].Value += 10;
                else if (pickaxe_level == 1)
                    WoodProgressBars[woodIndex].Value += 15;
                else if (pickaxe_level == 2)
                    WoodProgressBars[woodIndex].Value += 17;
                else if (pickaxe_level == 3)
                    WoodProgressBars[woodIndex].Value += 20;
                else if (pickaxe_level == 4)
                    WoodProgressBars[woodIndex].Value += 25;
            }
            catch
            {
                WoodProgressBars[woodIndex].Value = 100;
            }
            WoodProgressBars[woodIndex].Refresh();
            if (WoodProgressBars[woodIndex].Value == 100)
            {
                woods += 4;
                WoodPictureBoxes[woodIndex].Visible = false;
                WoodProgressBars[woodIndex].Value = 0;
                WoodProgressBars[woodIndex].Refresh();
                WoodProgressBars[woodIndex].Visible = false;
                timerWoodBreaking.Enabled = false;
            }
        }

        bool crafting = false;
        private void 合成ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            crafting = true;
            show_crafting();
        }

        private void pictureBoxExit_MouseHover(object sender, EventArgs e)
        {
            PictureBox picHover = (PictureBox)sender;
            picHover.Cursor = Cursors.Hand;
        }

        private void pictureBoxExit_MouseLeave(object sender, EventArgs e)
        {
            PictureBox picLeave = (PictureBox)sender;
            picLeave.Cursor = Cursors.Default;
        }

        int pickaxe_level = 0;
        int sword_level = 0;

        int woods = 0;
        int stones = 0;
        int irons = 0;
        int diamonds = 0;
        int obsidians = 0;

        private void show_crafting()
        {
            crafting = true;
            panelCraft.Location = new System.Drawing.Point(290, 40);
            panelCraft.Visible = true;
            foreach (Control ctrl in panelCraft.Controls)
            {
                ctrl.Visible = true;
            }
            // 持有物品數量

            labelWoodItem.Text = woods.ToString();
            labelStoneItem.Text = stones.ToString();
            labelIronItem.Text = irons.ToString();
            labelDiamondItem.Text = diamonds.ToString();
            labelObsidianItem.Text = obsidians.ToString();


            //鎬子等級圖示顯示

            if (pickaxe_level == 0)
            {
                pictureBoxPickaxe.Image = Image.FromFile("barrier.png");
            }
            else if (pickaxe_level == 1)
            {
                pictureBoxPickaxe.Image = Image.FromFile("wood pick.png");
            }
            else if (pickaxe_level == 2)
            {
                pictureBoxPickaxe.Image = Image.FromFile("stone pick.png");
            }
            else if (pickaxe_level == 3)
            {
                pictureBoxPickaxe.Image = Image.FromFile("iron pick.png");
            }
            else if (pickaxe_level == 3)
            {
                pictureBoxPickaxe.Image = Image.FromFile("iron pick.png");
            }
            else if (pickaxe_level == 4)
            {
                pictureBoxPickaxe.Image = Image.FromFile("diamond pick.png");
            }

            //劍等級圖示顯示

            if (sword_level == 0)
            {
                pictureBoxSword.Image = Image.FromFile("barrier.png");
            }
            else if (sword_level == 1)
            {
                pictureBoxSword.Image = Image.FromFile("wood sword.png");
            }
            else if (sword_level == 2)
            {
                pictureBoxSword.Image = Image.FromFile("stone sword.png");
            }
            else if (sword_level == 3)
            {
                pictureBoxSword.Image = Image.FromFile("iron sword.png");
            }
            else if (sword_level == 4)
            {
                pictureBoxSword.Image = Image.FromFile("diamond sword.png");
            }


            labelColorChange();

        }

        private void pictureBoxCraftingUI_Click(object sender, EventArgs e)
        {

        }

        private void pictureBoxExit_Click(object sender, EventArgs e)
        {
            panelCraft.Visible = false;
        }


        //工具合成
        private void pictureBoxWoodPickCraft_Click(object sender, EventArgs e)
        {
            if (woods >= 5 && pickaxe_level < 1)
            {
                woods -= 5;
                pickaxe_level = 1;
                pictureBoxPickaxe.Image = Image.FromFile("wood pick.png");
                labelColorChange();
            }
        }

        private void pictureBoxStonePickCraft_Click(object sender, EventArgs e)
        {
            if (woods >= 2 && stones >= 3 && pickaxe_level < 2)
            {
                woods -= 2;
                stones -= 3;
                pickaxe_level = 2;
                pictureBoxPickaxe.Image = Image.FromFile("stone pick.png");
                labelColorChange();
            }
        }

        private void pictureBoxIronPickCraft_Click(object sender, EventArgs e)
        {
            if (woods >= 2 && irons >= 3 && pickaxe_level < 3)
            {
                woods -= 2;
                irons -= 3;
                pickaxe_level = 3;
                pictureBoxPickaxe.Image = Image.FromFile("iron pick.png");
                labelColorChange();
            }
        }

        private void pictureBoxDiamondPickCraft_Click(object sender, EventArgs e)
        {
            if (woods >= 2 && diamonds >= 3 && pickaxe_level < 4)
            {
                woods -= 2;
                diamonds -= 3;
                pickaxe_level = 4;
                pictureBoxPickaxe.Image = Image.FromFile("diamond pick.png");
                labelColorChange();
            }
        }

        //物品合成後更新label(合成台內若材料足夠顯示黑色，材料不夠顯示紅色)
        private void labelColorChange()
        {
            labelWoodItem.Text = woods.ToString();
            labelStoneItem.Text = stones.ToString();
            labelIronItem.Text = irons.ToString();
            labelDiamondItem.Text = diamonds.ToString();
            labelObsidianItem.Text = obsidians.ToString();
            if (woods < 5)
            {
                labelWP_Wood.ForeColor = Color.Red;
            }
            else
            {
                labelWP_Wood.ForeColor = Color.Black;
            }
            if (woods < 2)
            {
                labelSP_Wood.ForeColor = Color.Red;
                labelIP_Wood.ForeColor = Color.Red;
                labelDP_Wood.ForeColor = Color.Red;

                labelSS_Wood.ForeColor = Color.Red;
                labelIS_Wood.ForeColor = Color.Red;
                labelDS_Wood.ForeColor = Color.Red;
            }
            else
            {
                labelSP_Wood.ForeColor = Color.Black;
                labelIP_Wood.ForeColor = Color.Black;
                labelDP_Wood.ForeColor = Color.Black;

                labelSS_Wood.ForeColor = Color.Black;
                labelIS_Wood.ForeColor = Color.Black;
                labelDS_Wood.ForeColor = Color.Black;
            }

            labelNP_Obsidian.ForeColor = (obsidians < 2) ? Color.Red : Color.Black;
            labelF_Stone.ForeColor = (stones < 8) ? Color.Red : Color.Black;
            labelWS_Wood.ForeColor = (woods < 4) ? Color.Red : Color.Black;
            labelSP_Stone.ForeColor = (stones < 3) ? Color.Red : Color.Black;
            labelSS_Stone.ForeColor = (stones < 2) ? Color.Red : Color.Black;
            labelIP_Iron.ForeColor = (irons < 3) ? Color.Red : Color.Black;
            labelIS_Iron.ForeColor = (irons < 2) ? Color.Red : Color.Black;
            labelDP_Diamond.ForeColor = (diamonds < 3) ? Color.Red : Color.Black;
            labelDS_Diamond.ForeColor = (diamonds < 2) ? Color.Red : Color.Black;
        }

        private void pictureBoxWoodSwordCraft_Click(object sender, EventArgs e)
        {
            if (woods >= 4 && sword_level < 1)
            {
                woods -= 4;
                sword_level = 1;
                pictureBoxSword.Image = Image.FromFile("wood sword.png");
                labelColorChange();
            }
        }

        private void pictureBoxStoneSwordCraft_Click(object sender, EventArgs e)
        {
            if (woods >= 2 && stones >= 2 && sword_level < 2)
            {
                woods -= 2;
                stones -= 2;
                sword_level = 2;
                pictureBoxSword.Image = Image.FromFile("stone sword.png");
                labelColorChange();
            }
        }

        private void pictureBoxIronSwordCraft_Click(object sender, EventArgs e)
        {
            if (woods >= 2 && irons >= 2 && sword_level < 3)
            {
                woods -= 2;
                irons -= 2;
                sword_level = 3;
                pictureBoxSword.Image = Image.FromFile("iron sword.png");
                labelColorChange();
            }
        }

        private void pictureBoxDiamondSwordCraft_Click(object sender, EventArgs e)
        {
            if (woods >= 2 && diamonds >= 2 && sword_level < 4)
            {
                woods -= 2;
                diamonds -= 2;
                sword_level = 4;
                pictureBoxSword.Image = Image.FromFile("diamond sword.png");
                labelColorChange();
            }
        }

        private void pictureBoxNetherPortalCraft_Click(object sender, EventArgs e)
        {
            if (obsidians >= 2 && have_end == false)
            {
                obsidians -= 2;
                pictureBoxNetherPortal.Visible = true;
                panelCraft.BringToFront();
                labelColorChange();
                have_nether = true;
            }
        }

        private void pictureBoxFurnaceCraft_Click(object sender, EventArgs e)
        {
            if (stones >= 8 && have_furnace == false)
            {
                stones -= 8;
                pictureBoxFurnace.Visible = true;
                labelColorChange();
                have_furnace = true;
            }
        }

        //破壞方塊
        private void pictureBoxStone0_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox picBox = (PictureBox)sender;
            if (e.Button == MouseButtons.Left)
            {
                string picBoxName = picBox.Name;
                string picBoxNumber = picBoxName.Substring("pictureBoxStone".Length);
                int picBoxIndex = int.Parse(picBoxNumber);
                stoneIndex = picBoxIndex;
                is_MouseDown = true;
                timerStoneBreaking.Interval = 150;
                timerStoneBreaking.Enabled = true;
                StoneProgressBars[stoneIndex].Visible = true;
                StoneProgressBars[stoneIndex].BringToFront();
            }
        }

        private void timerStoneBreaking_Tick(object sender, EventArgs e)
        {
            try
            {
                if (pickaxe_level == 0)
                    StoneProgressBars[stoneIndex].Value += 2;
                else if (pickaxe_level == 1)
                    StoneProgressBars[stoneIndex].Value += 15;
                else if (pickaxe_level == 2)
                    StoneProgressBars[stoneIndex].Value += 17;
                else if (pickaxe_level == 3)
                    StoneProgressBars[stoneIndex].Value += 20;
                else if (pickaxe_level == 4)
                    StoneProgressBars[stoneIndex].Value += 25;
            }
            catch
            {
                StoneProgressBars[stoneIndex].Value = 100;
            }
            StoneProgressBars[stoneIndex].Refresh();
            if (StoneProgressBars[stoneIndex].Value == 100)
            {
                if (pickaxe_level >= 1)
                    stones += 1;
                StonePictureBoxes[stoneIndex].Visible = false;
                StoneProgressBars[stoneIndex].Value = 0;
                StoneProgressBars[stoneIndex].Refresh();
                StoneProgressBars[stoneIndex].Visible = false;
                timerStoneBreaking.Enabled = false;
            }
        }

        private void pictureBoxStone0_MouseUp(object sender, MouseEventArgs e)
        {
            PictureBox picBox = (PictureBox)sender;
            if (e.Button == MouseButtons.Left)
            {
                string picBoxName = picBox.Name;
                string picBoxNumber = picBoxName.Substring("pictureBoxStone".Length);
                int picBoxIndex = int.Parse(picBoxNumber);
                stoneIndex = picBoxIndex;
                is_MouseDown = false;
                timerStoneBreaking.Enabled = false;
                StoneProgressBars[stoneIndex].Value = 0;
                StoneProgressBars[stoneIndex].Refresh();
                StoneProgressBars[stoneIndex].Visible = false;
            }
        }

        private List<ProgressBar> IronProgressBars = new List<ProgressBar>();
        private List<PictureBox> IronPictureBoxes = new List<PictureBox>();
        int ironIndex = 0;
        int ironOres = 0;
        private void pictureBoxIron0_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox picBox = (PictureBox)sender;
            if (e.Button == MouseButtons.Left)
            {
                string picBoxName = picBox.Name;
                string picBoxNumber = picBoxName.Substring("pictureBoxIron".Length);
                int picBoxIndex = int.Parse(picBoxNumber);
                ironIndex = picBoxIndex;
                is_MouseDown = true;
                timerIronBreaking.Interval = 150;
                timerIronBreaking.Enabled = true;
                IronProgressBars[ironIndex].Visible = true;
                IronProgressBars[ironIndex].BringToFront();
            }
        }

        private void timerIronBreaking_Tick(object sender, EventArgs e)
        {
            try
            {
                if (pickaxe_level == 0)
                    IronProgressBars[ironIndex].Value += 2;
                else if (pickaxe_level == 1)
                    IronProgressBars[ironIndex].Value += 5;
                else if (pickaxe_level == 2)
                    IronProgressBars[ironIndex].Value += 17;
                else if (pickaxe_level == 3)
                    IronProgressBars[ironIndex].Value += 20;
                else if (pickaxe_level == 4)
                    IronProgressBars[ironIndex].Value += 25;
            }
            catch
            {
                IronProgressBars[ironIndex].Value = 100;
            }
            IronProgressBars[ironIndex].Refresh();
            if (IronProgressBars[ironIndex].Value == 100)
            {
                if (pickaxe_level >= 2)
                    ironOres += 1;
                IronPictureBoxes[ironIndex].Visible = false;
                IronProgressBars[ironIndex].Value = 0;
                IronProgressBars[ironIndex].Refresh();
                IronProgressBars[ironIndex].Visible = false;
                timerIronBreaking.Enabled = false;
            }
        }

        //鬆開滑鼠重製progressbar的value和隱藏進度條
        private void pictureBoxIron0_MouseUp(object sender, MouseEventArgs e)
        {
            PictureBox picBox = (PictureBox)sender;
            if (e.Button == MouseButtons.Left)
            {
                string picBoxName = picBox.Name;
                string picBoxNumber = picBoxName.Substring("pictureBoxIron".Length);
                int picBoxIndex = int.Parse(picBoxNumber);
                ironIndex = picBoxIndex;
                is_MouseDown = false;
                timerIronBreaking.Enabled = false;
                IronProgressBars[ironIndex].Value = 0;
                IronProgressBars[ironIndex].Refresh();
                IronProgressBars[ironIndex].Visible = false;
            }
        }

        private void pictureBoxFurnaceExit_Click(object sender, EventArgs e)
        {
            panelFurnaceUI.Visible = false;
        }

        private List<ProgressBar> CoalProgressBars = new List<ProgressBar>();
        private List<PictureBox> CoalPictureBoxes = new List<PictureBox>();
        int coalIndex = 0;
        private void pictureBoxCoal0_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox picBox = (PictureBox)sender;
            if (e.Button == MouseButtons.Left)
            {
                string picBoxName = picBox.Name;
                string picBoxNumber = picBoxName.Substring("pictureBoxCoal".Length);
                int picBoxIndex = int.Parse(picBoxNumber);
                coalIndex = picBoxIndex;
                is_MouseDown = true;
                timerCoalBreaking.Interval = 150;
                timerCoalBreaking.Enabled = true;
                CoalProgressBars[coalIndex].Visible = true;
                CoalProgressBars[coalIndex].BringToFront();
            }
        }

        int coals = 0;
        private void timerCoalBreaking_Tick(object sender, EventArgs e)
        {
            try
            {
                if (pickaxe_level == 0)
                    CoalProgressBars[coalIndex].Value += 2;
                else if (pickaxe_level == 1)
                    CoalProgressBars[coalIndex].Value += 15;
                else if (pickaxe_level == 2)
                    CoalProgressBars[coalIndex].Value += 17;
                else if (pickaxe_level == 3)
                    CoalProgressBars[coalIndex].Value += 20;
                else if (pickaxe_level == 4)
                    CoalProgressBars[coalIndex].Value += 25;
            }
            catch
            {
                CoalProgressBars[coalIndex].Value = 100;
            }
            CoalProgressBars[coalIndex].Refresh();
            if (CoalProgressBars[coalIndex].Value == 100)
            {
                if (pickaxe_level >= 1)
                    coals += 1;
                CoalPictureBoxes[coalIndex].Visible = false;
                CoalProgressBars[coalIndex].Value = 0;
                CoalProgressBars[coalIndex].Refresh();
                CoalProgressBars[coalIndex].Visible = false;
                timerCoalBreaking.Enabled = false;
            }
        }

        private void pictureBoxCoal0_MouseUp(object sender, MouseEventArgs e)
        {
            PictureBox picBox = (PictureBox)sender;
            if (e.Button == MouseButtons.Left)
            {
                string picBoxName = picBox.Name;
                string picBoxNumber = picBoxName.Substring("pictureBoxCoal".Length);
                int picBoxIndex = int.Parse(picBoxNumber);
                coalIndex = picBoxIndex;
                is_MouseDown = false;
                timerIronBreaking.Enabled = false;
                CoalProgressBars[coalIndex].Value = 0;
                CoalProgressBars[coalIndex].Refresh();
                CoalProgressBars[coalIndex].Visible = false;
            }
        }

        private List<ProgressBar> DiamondProgressBars = new List<ProgressBar>();
        private List<PictureBox> DiamondPictureBoxes = new List<PictureBox>();
        int diamondIndex = 0;
        private void pictureBoxDiamond1_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox picBox = (PictureBox)sender;
            if (e.Button == MouseButtons.Left)
            {
                string picBoxName = picBox.Name;
                string picBoxNumber = picBoxName.Substring("pictureBoxDiamond".Length);
                int picBoxIndex = int.Parse(picBoxNumber);
                diamondIndex = picBoxIndex;
                is_MouseDown = true;
                timerDiamondBreaking.Interval = 150;
                timerDiamondBreaking.Enabled = true;
                DiamondProgressBars[diamondIndex].Visible = true;
                DiamondProgressBars[diamondIndex].BringToFront();
            }
        }

        private void pictureBoxDiamond1_MouseUp(object sender, MouseEventArgs e)
        {
            PictureBox picBox = (PictureBox)sender;
            if (e.Button == MouseButtons.Left)
            {
                string picBoxName = picBox.Name;
                string picBoxNumber = picBoxName.Substring("pictureBoxDiamond".Length);
                int picBoxIndex = int.Parse(picBoxNumber);
                diamondIndex = picBoxIndex;
                is_MouseDown = false;
                timerDiamondBreaking.Enabled = false;
                DiamondProgressBars[diamondIndex].Value = 0;
                DiamondProgressBars[diamondIndex].Refresh();
                DiamondProgressBars[diamondIndex].Visible = false;
            }
        }

        private void timerDiamondBreaking_Tick(object sender, EventArgs e)
        {
            try
            {
                if (pickaxe_level == 0)
                    DiamondProgressBars[diamondIndex].Value += 2;
                else if (pickaxe_level == 1)
                    DiamondProgressBars[diamondIndex].Value += 3;
                else if (pickaxe_level == 2)
                    DiamondProgressBars[diamondIndex].Value += 4;
                else if (pickaxe_level == 3)
                    DiamondProgressBars[diamondIndex].Value += 20;
                else if (pickaxe_level == 4)
                    DiamondProgressBars[diamondIndex].Value += 25;
            }
            catch
            {
                DiamondProgressBars[diamondIndex].Value = 100;
            }
            DiamondProgressBars[diamondIndex].Refresh();
            if (DiamondProgressBars[diamondIndex].Value == 100)
            {
                if (pickaxe_level >= 3)
                    diamonds += 1;
                DiamondPictureBoxes[diamondIndex].Visible = false;
                DiamondProgressBars[diamondIndex].Value = 0;
                DiamondProgressBars[diamondIndex].Refresh();
                DiamondProgressBars[diamondIndex].Visible = false;
                timerDiamondBreaking.Enabled = false;
            }
        }

        private List<ProgressBar> ObProgressBars = new List<ProgressBar>();
        private List<PictureBox> ObPictureBoxes = new List<PictureBox>();
        int obIndex = 0;
        private void pictureBoxObsidian0_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox picBox = (PictureBox)sender;
            if (e.Button == MouseButtons.Left)
            {
                string picBoxName = picBox.Name;
                string picBoxNumber = picBoxName.Substring("pictureBoxObsidian".Length);
                int picBoxIndex = int.Parse(picBoxNumber);
                obIndex = picBoxIndex;
                is_MouseDown = true;
                timerObsidianBreaking.Interval = 150;
                timerObsidianBreaking.Enabled = true;
                ObProgressBars[obIndex].Visible = true;
                ObProgressBars[obIndex].BringToFront();
            }
        }

        private void timerObsidianBreaking_Tick(object sender, EventArgs e)
        {
            try
            {
                if (pickaxe_level == 0)
                    ObProgressBars[obIndex].Value += 2;
                else if (pickaxe_level == 1)
                    ObProgressBars[obIndex].Value += 3;
                else if (pickaxe_level == 2)
                    ObProgressBars[obIndex].Value += 4;
                else if (pickaxe_level == 3)
                    ObProgressBars[obIndex].Value += 5;
                else if (pickaxe_level == 4)
                    ObProgressBars[obIndex].Value += 15;
            }
            catch
            {
                ObProgressBars[obIndex].Value = 100;
            }
            ObProgressBars[obIndex].Refresh();
            if (ObProgressBars[obIndex].Value == 100)
            {
                if (pickaxe_level == 4)
                    obsidians += 1;
                ObPictureBoxes[obIndex].Visible = false;
                ObProgressBars[obIndex].Value = 0;
                ObProgressBars[obIndex].Refresh();
                ObProgressBars[obIndex].Visible = false;
                timerObsidianBreaking.Enabled = false;
            }
        }

        private void pictureBoxObsidian0_MouseUp(object sender, MouseEventArgs e)
        {
            PictureBox picBox = (PictureBox)sender;
            if (e.Button == MouseButtons.Left)
            {
                string picBoxName = picBox.Name;
                string picBoxNumber = picBoxName.Substring("pictureBoxObsidian".Length);
                int picBoxIndex = int.Parse(picBoxNumber);
                obIndex = picBoxIndex;
                is_MouseDown = false;
                timerObsidianBreaking.Enabled = false;
                ObProgressBars[obIndex].Value = 0;
                ObProgressBars[obIndex].Refresh();
                ObProgressBars[obIndex].Visible = false;
            }
        }

        private void 使用ToolStripMenuItem_Click(object sender, EventArgs e)
        {

            //顯示熔爐UI
            foreach (Control ctrl in panelFurnaceUI.Controls)
            {
                ctrl.Visible = true;
            }
            //先用不同的變數儲存熔爐UI的物品數量 之後如果有更新合成台的介面 可以直接用這些變數更新物品的數量
            dummyCoal = coals;
            dummyIron = ironOres;
            dummyWood = woods;
            panelFurnaceUI.Visible = true;
            panelFurnaceUI.BringToFront();
            if (toBurn == 0)
            {
                labelItemToBurn.Visible = false;
                pictureBoxItemToBurn.Visible = false;
            }
            labelItemToBurn.Text = toBurn.ToString();
            if (fuels == 0)
            {
                labelFuel.Visible = false;
                pictureBoxFuel.Visible = false;
            }
            labelFuel.Text = fuels.ToString();
            labelFurnaceItem.Visible = false;
            pictureBoxFurnaceItem.Visible = false;

            labelFurnaceIron.Text = ironOres.ToString();
            labelFurnaceCoal.Text = coals.ToString();
            labelFurnacePlank.Text = woods.ToString();
            labelFurnaceIron.ForeColor = (ironOres > 0) ? Color.Black : Color.Red;
            labelFurnaceCoal.ForeColor = (coals > 0) ? Color.Black : Color.Red;
            labelFurnacePlank.ForeColor = (woods > 0) ? Color.Black : Color.Red;
            labelFurnaceFire1.Visible = false;
            labelFurnaceFire2.Visible = false;
            labelFurnaceFire3.Visible = false;
            progressBarFurnace.Visible = false;
            if (fuels > 0 && toBurn > 0)
            {
                labelFurnaceFire1.Visible = true;
                labelFurnaceFire2.Visible = true;
                labelFurnaceFire3.Visible = true;
                progressBarFurnace.Visible = true;
            }
            if (furnaceIron >= 1)
            {
                labelFurnaceItem.Visible = true;
                pictureBoxFurnaceItem.Visible = true;
                labelFurnaceItem.Text = furnaceIron.ToString();
            }

        }

        int toBurn = 0;
        int fuels = 0;
        bool burning = false;
        int furnaceIron = 0;

        //點擊要拿去燒的物品後放到熔爐
        private void pictureBoxFurnaceIron_Click(object sender, EventArgs e)
        {
            //dummyIron = ironOres;
            if (dummyIron >= 1)
            {
                dummyIron -= 1;
                labelFurnaceIron.Text = dummyIron.ToString();
                toBurn += 1;
                labelFurnaceIron.ForeColor = (dummyIron > 0) ? Color.Black : Color.Red;
                labelItemToBurn.Visible = true;
                labelItemToBurn.Text = toBurn.ToString();
                pictureBoxItemToBurn.Visible = true;
                if (timerItemBurning.Enabled == false && fuels > 0 && toBurn > 0)
                {
                    timerItemBurning.Interval = 100;
                    timerItemBurning.Enabled = true;
                    labelFurnaceFire1.Visible = true;
                    labelFurnaceFire2.Visible = true;
                    labelFurnaceFire3.Visible = true;
                    burning = true;
                    progressBarFurnace.Visible = true;
                    pictureBoxFurnace.Image = Image.FromFile("furnace2.jpg");
                }
            }
        }

        bool woodBurning = false;
        bool coalBurning = false;
        int burningWoods = 0; int burningCoals = 0; int burningIrons = 0;
        private void pictureBoxFurnacePlank_Click(object sender, EventArgs e)
        {
            //dummyWood = woods;
            if (dummyWood >= 1 && coalBurning == false)
            {
                woodBurning = true;
                dummyWood -= 1;
                labelFurnacePlank.Text = dummyWood.ToString();
                fuels += 1;
                labelFurnacePlank.ForeColor = (dummyWood > 0) ? Color.Black : Color.Red;
                labelFuel.Visible = true;
                labelFuel.Text = fuels.ToString();
                pictureBoxFuel.Visible = true;
                pictureBoxFuel.Image = Image.FromFile("dark planks.png");
                if (timerItemBurning.Enabled == false && fuels > 0 && toBurn > 0)
                {
                    timerItemBurning.Interval = 100;
                    timerItemBurning.Enabled = true;
                    labelFurnaceFire1.Visible = true;
                    labelFurnaceFire2.Visible = true;
                    labelFurnaceFire3.Visible = true;
                    burning = true;
                    progressBarFurnace.Visible = true;
                    pictureBoxFurnace.Image = Image.FromFile("furnace2.jpg");
                }
            }
        }

        //燃料放置
        private void pictureBoxFurnaceCoal_Click(object sender, EventArgs e)
        {
            if (dummyCoal >= 1 && woodBurning == false)
            {
                coalBurning = true;
                dummyCoal -= 1;
                labelFurnaceCoal.Text = dummyCoal.ToString();
                fuels += 1;
                labelFurnaceCoal.ForeColor = (dummyCoal > 0) ? Color.Black : Color.Red;
                labelFuel.Visible = true;
                labelFuel.Text = fuels.ToString();
                pictureBoxFuel.Visible = true;
                pictureBoxFuel.Image = Image.FromFile("dark coal.png");
                if (timerItemBurning.Enabled == false && fuels > 0 && toBurn > 0)
                {
                    timerItemBurning.Interval = 100;
                    timerItemBurning.Enabled = true;
                    labelFurnaceFire1.Visible = true;
                    labelFurnaceFire2.Visible = true;
                    labelFurnaceFire3.Visible = true;
                    burning = true;
                    progressBarFurnace.Visible = true;
                    pictureBoxFurnace.Image = Image.FromFile("furnace2.jpg");
                }
            }

        }

        bool furnaceEnd = false;

        //燒鐵的計時器 跑progressbar 並更新熔爐的狀態 跑完progressbar後更新物品數量
        private void timerItemBurning_Tick(object sender, EventArgs e)
        {
            progressBarFurnace.Value += 2;
            if (progressBarFurnace.Value == 100)
            {
                progressBarFurnace.Value = 0;
                ironOres -= 1;
                dummyIron -= 1;
                fuels -= 1;
                toBurn -= 1;
                if (fuels == 0)
                {
                    labelFurnaceFire1.Visible = false;
                    labelFurnaceFire2.Visible = false;
                    labelFurnaceFire3.Visible = false;
                    progressBarFurnace.Visible = false;
                    pictureBoxFuel.Visible = false;
                    labelFuel.Visible = false;
                    pictureBoxFurnace.Image = Image.FromFile("furnace1.jpg");
                }
                else
                {
                    labelFuel.Text = fuels.ToString();
                }

                if (toBurn == 0)
                {
                    labelFurnaceFire1.Visible = false;
                    labelFurnaceFire2.Visible = false;
                    labelFurnaceFire3.Visible = false;
                    progressBarFurnace.Visible = false;
                    pictureBoxItemToBurn.Visible = false;
                    labelItemToBurn.Visible = false;
                    furnaceEnd = true;
                    pictureBoxFurnace.Image = Image.FromFile("furnace1.jpg");
                }
                else
                {
                    labelItemToBurn.Text = toBurn.ToString();
                }

                if (woodBurning)
                {
                    woods -= 1;
                }
                else if (coalBurning)
                {
                    coals -= 1;
                }

                if (fuels == 0 || toBurn == 0)
                {
                    timerItemBurning.Enabled = false;
                }

                furnaceIron += 1;
                labelFurnaceItem.Visible = true;
                labelFurnaceItem.Text = furnaceIron.ToString();
                pictureBoxFurnaceItem.Visible = true;
                if (furnaceEnd)
                {
                    pictureBoxFurnace.Image = Image.FromFile("furnace1.jpg");
                    furnaceEnd = false;
                    timerItemBurning.Enabled = false;
                }

            }
        }

        private void pictureBoxWoodItem_Click(object sender, EventArgs e)
        {
            woods += 1;
            labelWoodItem.Text = woods.ToString();
            labelColorChange();
        }

        private void pictureBoxStoneItem_Click(object sender, EventArgs e)
        {
            stones += 1;
            labelStoneItem.Text = stones.ToString();
            labelColorChange();
        }

        private void pictureBoxFurnaceItem_Click(object sender, EventArgs e)
        {
            irons += furnaceIron;
            furnaceIron = 0;
            labelFurnaceItem.Visible = false;
            labelFurnaceItem.Text = furnaceIron.ToString();
            pictureBoxFurnaceItem.Visible = false;
        }

        private void pictureBoxIronItem_Click(object sender, EventArgs e)
        {
            irons += 1;
            labelIronItem.Text = irons.ToString();
            labelColorChange();
        }

        private void pictureBoxDiamondItem_Click(object sender, EventArgs e)
        {
            diamonds += 1;
            labelDiamondItem.Text = diamonds.ToString();
            labelColorChange();
        }

        private void pictureBoxObsidianItem_Click(object sender, EventArgs e)
        {
            obsidians += 1;
            labelObsidianItem.Text = obsidians.ToString();
            labelColorChange();
        }

        private void 檢查ToolStripMenuItem8_Click(object sender, EventArgs e)
        {
            dummy = "合成台。可以合成物品。";
            DisplayDialog();
        }

        private void 檢查ToolStripMenuItem9_Click(object sender, EventArgs e)
        {
            dummy = "熔爐。好像只可以可以燒鐵...";
            DisplayDialog();
        }

        //主世界和地獄之間互相傳送
        private void timerNetherPortal_Tick(object sender, EventArgs e)
        {
            if (main)
            {
                scene = 4;
                nether = true;
                main = false;
                main_scene_changed();
            }
            else if (nether)
            {
                scene = 0;
                nether = false;
                main = true;
                main_scene_changed();
            }
            pictureBoxPerson.Location = new System.Drawing.Point(219, 163);
            timerNetherPortal.Enabled = false;
        }

        int end_eyes = 0;
        bool playerAttacking = false;


        //與Blaze戰鬥的第一個模式 滑鼠在picturebox邊界移動攻擊
        private void pictureBoxBlaze_MouseEnter(object sender, EventArgs e)
        {
            if (blazeMode == 2)
            {
                pictureBoxBlaze.Cursor = Cursors.Hand;
            }
            else if (blazeMode == 1)
            {
                playerAttacking = true;
            }
        }
        private void pictureBoxBlaze_MouseLeave(object sender, EventArgs e)
        {
            pictureBoxBlaze.Cursor = Cursors.Default;
            if (blazeMode == 1 && playerAttacking)
            {
                playerAttacking = false;
                if (sword_level == 0)
                {
                    BlazeHP -= 1;
                }
                else if (sword_level == 1)
                {
                    BlazeHP -= 2;
                }
                else if (sword_level == 2)
                {
                    BlazeHP -= 3;
                }
                else if (sword_level == 3)
                {
                    BlazeHP -= 4;
                }
                else if (sword_level == 4)
                {
                    BlazeHP -= 5;
                }
            }
            labelBlazeHP.Text = "Blaze HP: " + BlazeHP.ToString();
            if (BlazeHP <= 0)
            {
                labelAttack0.Visible = false;
                labelAttack1.Visible = false;
                labelAttack2.Visible = false;
                pictureBoxBlaze.Visible = false;
                fightingBlaze = false;
                timerBlazeAttack.Enabled = false;
                timerBlazeMode.Enabled = false;
                timerBlazeAttackColorChange.Enabled = false;
                end_eyes += 1;
                dummy = "你獲得了一顆終界之眼!";
                DisplayDialog();
            }
        }

        //與Blaze戰鬥的第一個模式 點擊picturebox攻擊
        private void pictureBoxBlaze_Click(object sender, EventArgs e) // blazemode == 2 -> 點picturebox攻擊
        {
            if (blazeMode == 2)
            {
                if (sword_level == 0)
                {
                    BlazeHP -= 1;
                }
                else if (sword_level == 1)
                {
                    BlazeHP -= 3;
                }
                else if (sword_level == 2)
                {
                    BlazeHP -= 7;
                }
                else if (sword_level == 3)
                {
                    BlazeHP -= 10;
                }
                else if (sword_level == 4)
                {
                    BlazeHP -= 12;
                }

                labelBlazeHP.Text = "Blaze HP: " + BlazeHP.ToString();

                if (BlazeHP <= 0)
                {
                    labelAttack0.Visible = false;
                    labelAttack1.Visible = false;
                    labelAttack2.Visible = false;
                    pictureBoxBlaze.Visible = false;
                    timerBlazeAttack.Enabled = false;
                    timerBlazeMode.Enabled = false;
                    timerBlazeAttackColorChange.Enabled = false;
                    end_eyes += 1;
                    fightingBlaze = false;
                    dummy = "你獲得了一顆終界之眼!";
                    DisplayDialog();
                }
            }
        }

        Random blazeModeTimer = new Random();

        //進入scene後每2-4秒切換blaze的模式
        private void timerBlazeMode_Tick(object sender, EventArgs e)
        {
            int blazeModeInterval = blazeModeTimer.Next(2000, 4000);
            timerBlazeMode.Interval = blazeModeInterval;
            if (blazeMode == 1)
            {
                blazeMode = 2;
                pictureBoxBlaze.BackColor = Color.Blue;
            }
            else if (blazeMode == 2)
            {
                blazeMode = 1;
                pictureBoxBlaze.BackColor = Color.Green;
            }
        }

        Random blazeAttackTimer = new Random();
        Random blazeAttackColorChangeTimer = new Random();
        private void timerBlazeAttack_Tick(object sender, EventArgs e) //進scene永遠跑 blaze範圍攻擊
        {
            int blazeAttackInterval = blazeAttackTimer.Next(1000, 2000);
            timerBlazeAttack.Interval = blazeAttackInterval;
            timerBlazeAttackColorChange.Enabled = true;
        }
        Random blazeAttack = new Random();
        bool showedAttackLabel = false;
        int attackLabel = -1;
        private void timerBlazeAttackColorChange_Tick(object sender, EventArgs e) //進scene永遠跑 blaze範圍攻擊
        {
            if (labelAttack0.Visible == false && labelAttack1.Visible == false && labelAttack2.Visible == false)
                attackLabel = blazeAttack.Next(0, 3);
            int blazeAttackColorChangeInterval = blazeAttackColorChangeTimer.Next(500, 1000);
            if (attackLabel == 0)
            {
                if (labelAttack0.Visible == true)
                {
                    labelAttack1.Visible = false;
                    labelAttack2.Visible = false;
                }
                if (labelAttack0.BackColor == Color.Red && labelAttack0.Visible == true)
                {
                    showedAttackLabel = true;
                    labelAttack1.Visible = false;
                    labelAttack2.Visible = false;
                }
                if (labelAttack0.Visible == false)
                {
                    labelAttack0.Visible = true;
                }

                if (showedAttackLabel)
                {
                    labelAttack0.Visible = false;
                    showedAttackLabel = false;
                }
            }
            else if (attackLabel == 1)
            {
                if (labelAttack1.Visible == true)
                {
                    labelAttack1.BackColor = Color.Red;
                    labelAttack0.Visible = false;
                    labelAttack2.Visible = false;
                }
                if (labelAttack1.BackColor == Color.Red && labelAttack1.Visible == true)
                {
                    showedAttackLabel = true;
                    labelAttack0.Visible = false;
                    labelAttack2.Visible = false;
                }
                if (labelAttack1.Visible == false)
                {
                    labelAttack1.Visible = true;
                }

                if (showedAttackLabel)
                {
                    labelAttack1.Visible = false;
                    showedAttackLabel = false;
                }
            }
            else if (attackLabel == 2)
            {
                if (labelAttack2.Visible == true)
                {
                    labelAttack2.BackColor = Color.Red;
                    labelAttack1.Visible = false;
                    labelAttack0.Visible = false;
                }
                if (labelAttack2.BackColor == Color.Red && labelAttack2.Visible == true)
                {
                    showedAttackLabel = true;
                    labelAttack1.Visible = false;
                    labelAttack0.Visible = false;
                }
                if (labelAttack2.Visible == false)
                {
                    labelAttack2.Visible = true;
                }

                if (showedAttackLabel)
                {
                    labelAttack2.Visible = false;
                    showedAttackLabel = false;
                }
            }
            timerBlazeAttack.Enabled = false;
        }

        private void labelFurnaceItem_MouseLeave(object sender, EventArgs e)
        {
            System.Windows.Forms.Label thing = (System.Windows.Forms.Label)sender;
            thing.Cursor = Cursors.Default;
        }

        private void labelFurnaceItem_MouseEnter(object sender, EventArgs e)
        {
            System.Windows.Forms.Label thing = (System.Windows.Forms.Label)sender;
            thing.Cursor = Cursors.Hand;
        }

        int selectFrame = 0;

        //檢查是否有通關物品
        private void 檢查ToolStripMenuItem10_Click(object sender, EventArgs e)
        {
            labelYes.Text = "好";
            labelNo.Text = "不好";
            if (end_eyes < 1 && end_portal_open == false)
            {
                selectFrame = 1;
                dummy = "你發現這個傳送門框架少了終界之眼，聽說去地獄打烈焰使者可以獲得。";
                DisplayDialog();
            }
            else if (end_eyes >= 1 && end_portal_open == false)
            {
                selectFrame = 1;
                dummy = $"你有{end_eyes}顆終界之眼 要放置嗎?";
                labelYes.Visible = true;
                labelNo.Visible = true;
                labelYes.Location = new System.Drawing.Point(510, 260);
                labelNo.Location = new System.Drawing.Point(510, 335);
                labelYes.BringToFront();
                labelNo.BringToFront();
                labelDialog.BringToFront();
                pictureBoxArrow.BringToFront();
                YesNo = true;
                DisplayDialog();
            }
            else
            {
                dummy = "這個傳送門框架已經放置了終界之眼。";
                DisplayDialog();
            }
        }
        bool end_portal_open = false;
        private void check_eye()
        {
            if (have_eye1 && have_eye5)
            {
                pictureBoxPortal.Visible = true;
                end_portal_open = true;
            }
        }

        private void 檢查ToolStripMenuItem11_Click(object sender, EventArgs e)
        {
            dummy = "這個傳送門框架已經放置了終界之眼。";
            DisplayDialog();
        }

        private void pictureBoxFurnaceItem_MouseEnter(object sender, EventArgs e)
        {
            PictureBox item = (PictureBox)sender;
            item.Cursor = Cursors.Hand;
        }

        private void 檢查ToolStripMenuItem12_Click(object sender, EventArgs e)
        {
            labelYes.Text = "好";
            labelNo.Text = "不好";
            if (end_eyes < 1 && end_portal_open == false)
            {
                selectFrame = 5;
                dummy = "你發現這個傳送門框架少了終界之眼，聽說去地獄打烈焰使者可以獲得。";
                DisplayDialog();
            }
            else if (end_eyes >= 1 && end_portal_open == false)
            {
                selectFrame = 5;
                dummy = $"你有{end_eyes}顆終界之眼 要放置嗎?";
                labelYes.Visible = true;
                labelNo.Visible = true;
                labelYes.Location = new System.Drawing.Point(510, 260);
                labelNo.Location = new System.Drawing.Point(510, 335);
                labelYes.BringToFront();
                labelNo.BringToFront();
                labelDialog.BringToFront();
                pictureBoxArrow.BringToFront();
                YesNo = true;
                DisplayDialog();
            }
            else
            {
                dummy = "這個傳送門框架已經放置了終界之眼。";
                DisplayDialog();
            }
        }

        private void labelObsidianItem_Click(object sender, EventArgs e)
        {
            end_eyes += 1;
        }
    }
}
