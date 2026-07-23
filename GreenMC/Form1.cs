using System;
using System.Drawing;
using System.Windows.Forms;

namespace GreenMC
{
    public partial class Form1 : Form
    {
        // Simple 2D prototype: top-down tile map, WASD movement, click-to-dig
        const int tileSize = 32;
        const int mapWidth = 25;
        const int mapHeight = 13;

        bool[,] dug = new bool[mapWidth, mapHeight];

        float playerX = 4.5f;
        float playerY = 4.5f;
        float speed = 3.5f; // tiles per second

        bool keyW, keyA, keyS, keyD;

        Random rnd = new Random();
        int curseLevel = 0;

        bool herobrineVisible = false;
        float herobrineX, herobrineY;
        int herobrineTimer = 0;

        // Horror features
        float sanity = 100f; // 0-100
        float sanityDecayBase = 0.02f; // per tick
        bool screenShake = false;
        int shakeFrames = 0;
        float shakeAmplitude = 0f;
        int hallucinationFrames = 0;
        int nextWhisperTick = 0;

        public Form1()
        {
            InitializeComponent();
            InitializeGame();
        }

        void InitializeGame()
        {
            // center player
            playerX = mapWidth / 2f;
            playerY = mapHeight / 2f;

            // fill map (all not dug)
            for (int x = 0; x < mapWidth; x++)
                for (int y = 0; y < mapHeight; y++)
                    dug[x, y] = false;

            lblInfo.Text = "Use WASD to move, click to dig. Beware the green eyes...";
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // simple fixed timestep movement (timer ~16ms)
            float dt = gameTimer.Interval / 1000f;
            float mvx = 0, mvy = 0;
            if (keyW) mvy -= 1;
            if (keyS) mvy += 1;
            if (keyA) mvx -= 1;
            if (keyD) mvx += 1;

            // normalize
            if (mvx != 0 || mvy != 0)
            {
                float len = (float)Math.Sqrt(mvx * mvx + mvy * mvy);
                mvx /= len; mvy /= len;
                playerX += mvx * speed * dt;
                playerY += mvy * speed * dt;
            }

            // clamp to map
            playerX = Math.Max(0.2f, Math.Min(mapWidth - 0.2f, playerX));
            playerY = Math.Max(0.2f, Math.Min(mapHeight - 0.2f, playerY));

            // Herobrine random appearances
            if (!herobrineVisible)
            {
                if (rnd.NextDouble() < 0.002) // rare trigger
                {
                    herobrineVisible = true;
                    herobrineTimer = 60 + rnd.Next(0, 120); // frames ~1-3s
                    // spawn near player but not on top
                    float angle = (float)(rnd.NextDouble() * Math.PI * 2);
                    herobrineX = playerX + (float)Math.Cos(angle) * (2.5f + (float)rnd.NextDouble() * 3f);
                    herobrineY = playerY + (float)Math.Sin(angle) * (2.5f + (float)rnd.NextDouble() * 3f);
                    curseLevel++;
                    lblInfo.Text = $"A presence... Curse: {curseLevel}";
                }
            }
            else
            {
                herobrineTimer--;
                // slowly move towards player
                float dx = playerX - herobrineX;
                float dy = playerY - herobrineY;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist > 0.1f)
                {
                    herobrineX += dx / dist * 0.02f; // slow creep
                    herobrineY += dy / dist * 0.02f;
                }

                if (herobrineTimer <= 0)
                {
                    herobrineVisible = false;
                    // major event when curse high
                    if (curseLevel >= 5)
                    {
                        // reset and show warning
                        curseLevel = 0;
                        lblInfo.Text = "The curse intensifies...";
                        TriggerMajorCurseEffect();
                    }
                    else
                    {
                        lblInfo.Text = "It fades...";
                    }
                }
            }

            // sanity decay increases with curse and events
            float decay = sanityDecayBase + curseLevel * 0.01f;
            if (herobrineVisible) decay += 0.05f;
            sanity -= decay;
            sanity = Math.Max(0f, sanity);

            // hallucinations when sanity low
            if (sanity <= 40f && hallucinationFrames <= 0 && rnd.NextDouble() < 0.01)
            {
                hallucinationFrames = 120 + rnd.Next(0, 240);
                lblInfo.Text = "You feel watched...";
            }

            if (hallucinationFrames > 0)
            {
                hallucinationFrames--;
                // occasional whispers (sound placeholder)
                if (nextWhisperTick <= 0)
                {
                    System.Media.SystemSounds.Beep.Play();
                    nextWhisperTick = 30 + rnd.Next(0, 90);
                }
                else nextWhisperTick--;
            }

            // screen shake decay
            if (shakeFrames > 0)
            {
                shakeFrames--;
                shakeAmplitude *= 0.99f;
                if (shakeFrames == 0) { screenShake = false; shakeAmplitude = 0f; }
            }

            // refresh
            gameBox.Invalidate();
        }

        private void gameBox_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            // optionally apply screen shake by translating the graphics context
            int offsetX = 0, offsetY = 0;
            if (screenShake && shakeAmplitude > 0f)
            {
                offsetX = (int)((rnd.NextDouble() * 2 - 1) * shakeAmplitude);
                offsetY = (int)((rnd.NextDouble() * 2 - 1) * shakeAmplitude);
                g.TranslateTransform(offsetX, offsetY);
            }

            g.Clear(Color.Black);

            // draw tiles
            for (int tx = 0; tx < mapWidth; tx++)
            {
                for (int ty = 0; ty < mapHeight; ty++)
                {
                    int rx = tx * tileSize;
                    int ry = ty * tileSize;
                    Rectangle rect = new Rectangle(rx, ry, tileSize - 1, tileSize - 1);
                    if (dug[tx, ty])
                        g.FillRectangle(Brushes.SaddleBrown, rect);
                    else
                        g.FillRectangle(Brushes.DarkOliveGreen, rect);
                }
            }

            // draw player
            int px = (int)(playerX * tileSize);
            int py = (int)(playerY * tileSize);
            Rectangle playerRect = new Rectangle(px - 8, py - 8, 16, 16);
            g.FillEllipse(Brushes.CornflowerBlue, playerRect);
            g.DrawEllipse(Pens.White, playerRect);

            // draw herobrine if visible
            if (herobrineVisible)
            {
                int hx = (int)(herobrineX * tileSize);
                int hy = (int)(herobrineY * tileSize);
                Rectangle body = new Rectangle(hx - 12, hy - 18, 24, 36);
                g.FillRectangle(Brushes.Black, body);
                // green eyes
                g.FillEllipse(Brushes.LimeGreen, new Rectangle(hx - 6, hy - 10, 6, 6));
                g.FillEllipse(Brushes.LimeGreen, new Rectangle(hx + 2, hy - 10, 6, 6));
            }

            // draw sanity overlay (darken and vignette)
            float darkness = 1f - (sanity / 100f);
            if (darkness > 0.02f)
            {
                int alpha = (int)Math.Min(200, darkness * 220);
                using (Brush b = new SolidBrush(Color.FromArgb(alpha, 0, 0, 0)))
                {
                    g.FillRectangle(b, 0, 0, gameBox.Width, gameBox.Height);
                }
                // green flicker when very low sanity
                if (sanity < 25f)
                {
                    using (Brush b2 = new SolidBrush(Color.FromArgb((int)(Math.Min(120, (25f - sanity) * 5)), 0, 255, 0)))
                    {
                        g.FillRectangle(b2, 0, 0, gameBox.Width, gameBox.Height);
                    }
                }
            }

            // draw hallucination artifacts
            if (hallucinationFrames > 0)
            {
                DrawCorruptionOverlay(g);
            }

            // undo transform if applied
            if (offsetX != 0 || offsetY != 0)
                g.ResetTransform();
        }

        void DrawCorruptionOverlay(Graphics g)
        {
            // draw random glyphs across screen
            using (Font f = new Font("Consolas", 12))
            using (Brush br = new SolidBrush(Color.FromArgb(120, 0, 255, 0)))
            {
                for (int i = 0; i < 60; i++)
                {
                    int gx = rnd.Next(0, gameBox.Width);
                    int gy = rnd.Next(0, gameBox.Height);
                    string s = RandomGlyphs(1 + rnd.Next(1, 6));
                    g.DrawString(s, f, br, gx, gy);
                }
            }
        }

        string RandomGlyphs(int len)
        {
            const string chars = "@#$%&*?!=/\\<>0123456789AZERTYUIOPQSDFGHJKLMWXCVBN";
            char[] buf = new char[len];
            for (int i = 0; i < len; i++) buf[i] = chars[rnd.Next(chars.Length)];
            return new string(buf);
        }

        private void gameBox_MouseClick(object sender, MouseEventArgs e)
        {
            // dig tile under mouse
            int tx = e.X / tileSize;
            int ty = e.Y / tileSize;
            if (tx >= 0 && tx < mapWidth && ty >= 0 && ty < mapHeight)
            {
                // digging may reveal cursed shards
                dug[tx, ty] = true;
                bool foundShard = (rnd.NextDouble() < 0.06); // small chance
                if (foundShard)
                {
                    curseLevel += 1 + rnd.Next(0, 2);
                    lblInfo.Text = $"You uncovered something... Curse: {curseLevel}";
                    System.Media.SystemSounds.Hand.Play();
                    // brief shake
                    TriggerShake(18, 6f);
                }
                else
                {
                    lblInfo.Text = $"Dug tile {tx},{ty}.";
                    System.Media.SystemSounds.Asterisk.Play();
                }
                gameBox.Invalidate();
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) keyW = true;
            if (e.KeyCode == Keys.S) keyS = true;
            if (e.KeyCode == Keys.A) keyA = true;
            if (e.KeyCode == Keys.D) keyD = true;
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) keyW = false;
            if (e.KeyCode == Keys.S) keyS = false;
            if (e.KeyCode == Keys.A) keyA = false;
            if (e.KeyCode == Keys.D) keyD = false;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // cleanup timer
            gameTimer.Enabled = false;
        }

        void TriggerShake(int frames, float amplitude)
        {
            shakeFrames = frames;
            shakeAmplitude = amplitude;
            screenShake = true;
        }

        void TriggerMajorCurseEffect()
        {
            // big shake, long hallucination
            TriggerShake(240, 18f);
            hallucinationFrames = 600;
            // sensory warning
            System.Media.SystemSounds.Hand.Play();
            lblInfo.Text = "Something has taken root...";
        }
    }
}
