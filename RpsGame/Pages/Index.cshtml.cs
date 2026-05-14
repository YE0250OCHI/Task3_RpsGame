using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RpsGame.Pages;

public class IndexModel : PageModel
{
    // ===== constant =====

    private enum HandType { Rock = 0, Scissors, Paper } // じゃんけんの手

    private readonly Dictionary<HandType, string> _hands = new()
        {
            [HandType.Rock] = "\u270A",
            [HandType.Scissors] = "\u270C\uFE0F",
            [HandType.Paper] = "\u270B"
        }; // グーチョキパー

    private readonly string[] _results = ["あいこ", "あなたの勝ち", "あなたの負け"]; // 結果

    private readonly (string PlayerBg, string CpuBg)[] _bgAttributes =
        [
            ("bg-warning-subtle", "bg-warning-subtle"),
            ("bg-success", "bg-danger"),
            ("bg-danger", "bg-success")
        ]; // 背景色

    private readonly string[] _textAttributes = ["text-black", "text-success", "text-danger"]; // 文字色



    // ===== properties =====

    public string PlayerHand { get; set; } = ""; // プレイヤーの手

    public string PlayerBackground { get; set; } = ""; // プレイヤーの手の背景色

    public string CpuHand { get; set; } = ""; // CPUの手

    public string CpuBackground { get; set; } = ""; // CPUの手の背景色

    public string ResultText { get; set; } = ""; // じゃんけんの結果

    public string ResultForeground { get; set; } = ""; // 結果の文字色


    // ===== commands =====

    public void OnGet(){ }

    public void OnPostRock() =>
        RunRpsGame(HandType.Rock);
    public void OnPostScissors() =>
        RunRpsGame(HandType.Scissors);
    public void OnPostPaper() =>
        RunRpsGame(HandType.Paper);

    private void RunRpsGame(HandType playerHand)
    {
        // 判定
        int playerHandNum = (int)playerHand;
        int maxCount = Enum.GetValues<HandType>().Length;
        int cpuHandNum = Random.Shared.Next(maxCount);

        int result = (cpuHandNum - playerHandNum + maxCount) % maxCount;
        // xxxHandNum : 0:グー、1:チョキ、2:パー
        // result=0 の時はあいこ
        // 0-0 1-1 2-2
        // result=1 の時はプレイヤー勝利
        // (0-2+3)%3 (1-0+3)%3 (2-1+3)%3
        // result=2 のときはプレイヤー敗北
        // (0-1+3)%3 (1-2+3)%3 (2-0+3)%3

        // 表示反映
        PlayerHand = _hands[playerHand]; // プレイヤーの手
        PlayerBackground = _bgAttributes[result].PlayerBg; // プレイヤーの手の背景色

        CpuHand = _hands[(HandType)cpuHandNum]; // CPUの手
        CpuBackground = _bgAttributes[result].CpuBg; // CPUの手の背景色

        ResultText = _results[result]; // じゃんけんの結果
        ResultForeground = _textAttributes[result]; // 結果の文字色
    }
}
