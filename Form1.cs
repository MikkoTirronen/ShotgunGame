using ShotgunGame.classes;

public partial class Form1 : Form
{
    private Game _game;

    public Form1()
    {
        InitializeComponent();
        _game = new Game();

        buttonShoot.Click += (s, e) => DoMove("shoot");
        buttonReload.Click += (s, e) => DoMove("reload");
        buttonBlock.Click += (s, e) => DoMove("block");
        buttonNewGame.Click += (s, e) => { _game.Reset(); textBoxLog.Text = ""; };
    }

    private void DoMove(string move)
{
    _game.PlayerMove(move);
    textBoxLog.Text = _game.Log;

    // Scroll to the bottom automatically
    textBoxLog.SelectionStart = textBoxLog.Text.Length;
    textBoxLog.ScrollToCaret();
}
}
