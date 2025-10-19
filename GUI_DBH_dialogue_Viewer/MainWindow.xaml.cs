using System.Text;
using System.Windows;
using System.IO;


namespace GUI_DBH_dialogue_Viewer;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private DialogueList dialogues = new DialogueList();

    private Dictionary<string, List<Dialogue>> groupedByClass;

    public MainWindow()
    {
        InitializeComponent();
        string filepath = @"C:\Users\summe\Downloads\eng_flat.csv";
        LoadDialoguesFromCsv(filepath);

    }

    private void LoadDialoguesFromCsv(string csvPath)
    {
        if (!File.Exists(csvPath))
            return;

        foreach (var line in File.ReadAllLines(csvPath))
        {
            var parts = line.Split(',');
            if (parts.Length < 3)
                continue;

            if (int.TryParse(parts[0], out int order))
            {
                string id = parts[1];
                string content = parts[2];
                dialogues.Add(order, id, content);
            }
        }
    }

    private Dictionary<string, int> GetDialogueClasses()
    {
        return dialogues
            .Select(d => {
                var parts = d.Dialogue_ID.Split('_');
                return parts.Length > 0
                    ? parts[0]
                    : d.Dialogue_ID;
            })
            .Where(prefix => !string.IsNullOrEmpty(prefix))
            .GroupBy(prefix => prefix)
            .ToDictionary(
                grp => grp.Key,
                grp => grp.Count()
            );
    }


    private void Button_Click(object sender, RoutedEventArgs e)
    {
        
    }

    private void Sort_Click(object sender, RoutedEventArgs e)
    {
        
        var sb = new StringBuilder();
        var current = dialogues.Head;

        while (current != null)
        {
            sb.AppendLine(current.ToString());
            current = current.next;
        }

        // Insert into the TextBox
        LargeTextBox.Text = sb.ToString();
    }

}