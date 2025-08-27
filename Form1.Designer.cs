partial class Form1
{
    private Button buttonShoot;
    private Button buttonReload;
    private Button buttonBlock;
    private Button buttonNewGame;
    private TextBox textBoxLog;

    private void InitializeComponent()
    {
        buttonShoot = new Button { Text = "Shoot", Location = new Point(20, 20), Size = new Size(80, 30) };
        buttonReload = new Button { Text = "Reload", Location = new Point(120, 20), Size = new Size(80, 30) };
        buttonBlock = new Button { Text = "Block", Location = new Point(220, 20), Size = new Size(80, 30) };
        textBoxLog = new TextBox { Location = new Point(20,60), Size = new Size(280, 200), Multiline = true, ReadOnly = true };
        buttonNewGame = new Button { Text = "New Game", Location = new Point(110, 280), Size = new Size(100, 30) };

        Controls.Add(buttonShoot);
        Controls.Add(buttonReload);
        Controls.Add(buttonBlock);
        Controls.Add(buttonNewGame);
        Controls.Add(textBoxLog);

        ClientSize = new Size(340, 320);
        Text = "Shotgun Game";
    }
}
