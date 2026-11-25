
using System;
using System.Drawing;
using System.Windows.Forms;

public static class PromptDialog
{
    public static string Show(string title, string message, string defaultValue = "")
    {
        using (Form prompt = new Form())
        {
            prompt.Width = 400;
            prompt.Height = 160;
            prompt.Text = title;
            prompt.StartPosition = FormStartPosition.CenterParent;
            prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
            prompt.MaximizeBox = false;
            prompt.MinimizeBox = false;

            Label label = new Label()
            {
                Left = 10,
                Top = 10,
                Width = 360,
                Text = message
            };

            TextBox textBox = new TextBox()
            {
                Left = 10,
                Top = 40,
                Width = 360,
                Text = defaultValue
            };

            Button confirm = new Button()
            {
                Text = "OK",
                Left = 290,
                Top = 75,
                Width = 80,
                DialogResult = DialogResult.OK
            };

            Button cancel = new Button()
            {
                Text = "Cancel",
                Left = 200,
                Top = 75,
                Width = 80,
                DialogResult = DialogResult.Cancel
            };

            prompt.Controls.Add(label);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirm);
            prompt.Controls.Add(cancel);

            prompt.AcceptButton = confirm;
            prompt.CancelButton = cancel;

            textBox.SelectAll();

            return prompt.ShowDialog() == DialogResult.OK
                ? textBox.Text
                : null;
        }
    }
}
