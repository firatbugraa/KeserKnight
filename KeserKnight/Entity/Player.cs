using System;
using System.Drawing;

namespace KeserKnight.Entity
{
    public class Player
    {
        // --- GEOMETRİK SINIRLAR ---
        private int _x, _y, _width, _height;
        public int X { get => _x; set { _x = value; UpdateHitbox(); } }
        public int Y { get => _y; set { _y = value; UpdateHitbox(); } }
        public int Width => _width;
        public int Height => _height;
        public Rectangle Hitbox { get; private set; }

        // --- MİLİMETRİK GÖRSEL AYARLARI (RESME TAM UYUMLU) ---
        private Image idleSheet = KeserKnight.Properties.Resources.keser_knight_idle_sheet;

        private int totalFrames = 2;       // Yan yana tam 2 kare var
        private int frameWidth = 125;      // Tam 125 piksel temiz genişlik
        private int sourceHeight = 116;    // Resmin orijinal ham yüksekliği

        private int currentFrame = 0;
        private int animationSpeed = 12;   // İdeal bekleme nefes alma hızı
        private int animationCounter = 0;

        // --- HAREKET SİSTEMİ ---
        public enum Direction { Left, Right }
        public Direction CurrentDirection { get; set; } = Direction.Right;
        public bool MoveLeft { get; set; } = false;
        public bool MoveRight { get; set; } = false;
        public int Speed { get; set; } = 14;

        // --- FİZİK VE CAN SİSTEMİ ---
        public bool IsJumping { get; set; } = false;
        public int VerticalVelocity { get; set; } = 0;
        public int Gravity { get; set; } = 3;
        public int JumpPower { get; set; } = -38;
        public int MaxHealth { get; set; } = 3;
        public int CurrentHealth { get; set; } = 3;
        public bool IsInvincible { get; set; } = false;
        public int InvincibilityTimer { get; set; } = 0;
        public int InvincibilityDuration { get; set; } = 40;
        public bool IsAttacking { get; set; } = false;
        public int AttackTimer { get; set; } = 0;
        public int AttackDuration { get; set; } = 10;
        public Rectangle AttackHitbox { get; set; }

        public Player(int x, int y, int width, int height)
        {
            _x = x;
            _y = y;
            _width = width;
            _height = height;
            UpdateHitbox();
        }

        private void UpdateHitbox()
        {
            int paddingX = 25;

            Hitbox = new Rectangle(
                _x + paddingX,
                _y,
                _width - (paddingX * 2),
                _height
            );
        }

        public void Update()
        {
            if (!MoveLeft && !MoveRight && !IsJumping)
            {
                animationCounter++;
                if (animationCounter >= animationSpeed)
                {
                    animationCounter = 0;
                    currentFrame++;
                    if (currentFrame >= totalFrames) currentFrame = 0;
                }
            }
            else
            {
                currentFrame = 0;
                animationCounter = 0;
            }

            if (IsInvincible)
            {
                InvincibilityTimer++;
                if (InvincibilityTimer >= InvincibilityDuration) IsInvincible = false;
            }

            if (IsAttacking)
            {
                AttackTimer++;
                if (AttackTimer >= AttackDuration)
                {
                    IsAttacking = false;
                    AttackHitbox = Rectangle.Empty;
                }
            }
        }

        // --- MİKRO-OFFSET STABİLİZASYONLU YENİ ÇIZIM MOTORU ---
        public void Draw(Graphics g)
        {
            int drawX = _x;
            int drawY = _y;

            // --- KESİN AYAK SABİTLEME KALKANI ---
            // Karakter 2. karede sola ve aşağı kaydığı için, biz onu matematiksel olarak
            // tam tersi yöne yani SAĞA (+3) ve YUKARI (-3) doğru çekerek çiviliyoruz usta!
            if (currentFrame == 1)
            {
                drawX += 3; // Sol kaymayı nötrlemek için sağa ittik
                drawY -= 3; // Yere girmeyi (aşağı kaymayı) engellemek için yukarı çektik usta!
            }

            Rectangle drawRect = new Rectangle(drawX, drawY, _width, _height);
            Rectangle sourceRect = new Rectangle(currentFrame * frameWidth, 0, frameWidth, sourceHeight);

            if (CurrentDirection == Direction.Left)
            {
                // Sola bakarken de çizim matrisini pürüzsüzce ters katla usta
                g.DrawImage(
                    idleSheet,
                    new Rectangle(drawRect.X + drawRect.Width, drawRect.Y, -drawRect.Width, drawRect.Height),
                    sourceRect,
                    GraphicsUnit.Pixel
                );
            }
            else
            {
                // Sağa bakarken stabilizasyonlu hali bas usta
                g.DrawImage(idleSheet, drawRect, sourceRect, GraphicsUnit.Pixel);
            }
        }

        public bool TakeDamage() { if (IsInvincible) return false; CurrentHealth--; if (CurrentHealth <= 0) return true; IsInvincible = true; InvincibilityTimer = 0; return false; }
        public void Reset(int startX, int startY) { CurrentHealth = MaxHealth; IsInvincible = false; InvincibilityTimer = 0; IsJumping = false; IsAttacking = false; AttackTimer = 0; MoveLeft = false; MoveRight = false; VerticalVelocity = 0; _x = startX; _y = startY; CurrentDirection = Direction.Right; AttackHitbox = Rectangle.Empty; UpdateHitbox(); }
    }
}