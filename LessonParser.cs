static class LessonParser
{
    // Условие: README.md, пункт 1.
    public static Lesson? ParseLine(string line)
    {
        string[] parts = line.Split(';');
        if (parts.Length != 4)
            return null;

        if (!int.TryParse(parts[0].Trim(), out int day) || day < 1 || day > 6)
            return null;

        if (!int.TryParse(parts[1].Trim(), out int pair) || pair < 1 || pair > 6)
            return null;

        string subject = parts[2].Trim();
        if (subject == "")
            return null;

        string room = parts[3].Trim();
        return new Lesson(day, pair, subject, room);
    }
}
