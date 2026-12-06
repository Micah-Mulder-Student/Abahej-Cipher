string[] Encode()
{
    Console.WriteLine("What would you like to encode?");
    string input = Console.ReadLine() ?? "";
    string[] wordArr = input.Split(' ');
    for (int i = 0; i < wordArr.Length; i++)
    {
        // Removes the last vowel of each word
        for (int l = wordArr[i].Length - 1; l >= 0; l--)
        {
            char c = char.ToLower(wordArr[i][l]);
            if (c.Equals('a') || c.Equals('e') || c.Equals('i') || c.Equals('o') || c.Equals('u') || c.Equals('y'))
            {
                wordArr[i] = wordArr[i].Remove(l, 1);
                break;
            }
        }
        // Shuffles the word
        string wordI = wordArr[i];
        if (wordI.Length > 1 && !(wordI.ToLower().Equals("a") || wordI.ToLower().Equals("e") || wordI.ToLower().Equals("i") || wordI.ToLower().Equals("o") || wordI.ToLower().Equals("u") || wordI.ToLower().Equals("y")))
        {
            wordArr[i] = wordI.Substring(wordI.Length - 1);
            wordArr[i] += wordI.Substring(1, wordI.Length - 2);
            wordArr[i] += wordI.Substring(0, 1);
        }
    }
    return wordArr;
}

string[] encodedMessage = Encode();
Console.WriteLine(string.Join(" ", encodedMessage));