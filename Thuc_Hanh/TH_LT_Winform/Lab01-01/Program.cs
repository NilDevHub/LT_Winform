Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("===TRO CHOI DOAN SO===");
Console.WriteLine("Quy luat: -: So khong co trong so bi mat, +: Dung so va dung vi tri, ?: Dung so nhung sai vi tri");
Random random = new Random();
int targetNumber = random.Next(100, 1000);
string targetString = targetNumber.ToString();
int attempts = 1, MAX_GUESS = 7;
string guess = "", feedback = "";

while (feedback != "+++" && attempts <= MAX_GUESS)
{
    Console.Write($"Lần đoán thứ {attempts}: ");
    guess = Console.ReadLine();
    if (guess == null || guess.Length != 3 || !int.TryParse(guess, out int soDoan) || soDoan < 100 || soDoan > 999)
    {
        Console.WriteLine("Vui lòng nhập một số có 3 chữ số.");
        continue;
    }
    feedback = GetFeedback(targetString, guess);
    Console.WriteLine($"Phản hồi: {feedback}");
    attempts++;
}

if (feedback == "+++")
{
    Console.WriteLine($"Chúc mừng! Bạn đã đoán đúng số {targetNumber} trong {attempts - 1} lần đoán.");
}
else
{
    Console.WriteLine($"Bạn đã hết lượt đoán. Số đúng là: {targetNumber}");
}

static string GetFeedback(string target, string guess)
{
    string feedback = "";
    for (int i = 0; i < target.Length; i++)
    {
        if (target[i] == guess[i])
        {
            feedback += "+";
        }
        else if (target.Contains(guess[i]))
        {
            feedback += "?";
        }
        else
        {
            feedback += "-";
        }
    }
    return feedback;
}