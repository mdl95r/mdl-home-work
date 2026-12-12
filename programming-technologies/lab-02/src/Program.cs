using Lab2_Bogomolov_Var9.Data;
using Lab2_Bogomolov_Var9.Services;
using Lab2_Bogomolov_Var9.Models;

internal static class Program
{
  private static void UpdateTable(
      DataGridView table,
      List<SurveyResult> results
  )
  {
    table.Rows.Clear();
    foreach (var result in results)
    {
      var respondent = result.Respondent;
      string answer = result.Answer ? "Да" : "Нет";

      table.Rows.Add(
        respondent.LastName,
        respondent.FirstName,
        respondent.Patronymic,
        respondent.Gender,
        respondent.Age,
        respondent.Education,
        answer
      );
    }
  }

  [STAThread]
  static void Main()
  {
    ApplicationConfiguration.Initialize();
    var manager = new SurveyManager(MockData.Results);
    ResultFilter currentFilter = ResultFilter.All;

    var form = new Form
    {
      Text = "Опросник",
      Width = 800,
      Height = 600,
    };

    var panel = new FlowLayoutPanel
    {
      Dock = DockStyle.Fill,
      FlowDirection = FlowDirection.TopDown,
      WrapContents = false,
      Padding = new Padding(20),
      AutoScroll = true,
    };

    var grid = new TableLayoutPanel
    {
      ColumnCount = 2,
      RowCount = 6,
      AutoSize = true
    };

    grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
    grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));

    var lastNameLabel = new Label
    {
      Text = "Фамилия",
      AutoSize = true
    };

    grid.Controls.Add(lastNameLabel, 0, 0);

    var lastNameInput = new TextBox
    {
      PlaceholderText = "Фамилия",
      Width = 200
    };

    grid.Controls.Add(lastNameInput, 1, 0);

    var firstNameLabel = new Label
    {
      Text = "Имя",
      AutoSize = true
    };

    grid.Controls.Add(firstNameLabel, 0, 1);

    var firstNameInput = new TextBox
    {
      PlaceholderText = "Имя",
      Width = 200
    };

    grid.Controls.Add(firstNameInput, 1, 1);

    var patronymicLabel = new Label
    {
      Text = "Отчество",
      AutoSize = true
    };

    grid.Controls.Add(patronymicLabel, 0, 2);

    var patronymicInput = new TextBox
    {
      PlaceholderText = "Отчество",
      Width = 200
    };

    grid.Controls.Add(patronymicInput, 1, 2);

    var genderLabel = new Label
    {
      Text = "Пол",
      AutoSize = true
    };

    grid.Controls.Add(genderLabel, 0, 3);

    var genderList = new ComboBox
    {
      Width = 200,
      DropDownStyle = ComboBoxStyle.DropDownList,
      DataSource = Enum.GetValues<Gender>()
    };

    grid.Controls.Add(genderList, 1, 3);

    var ageLabel = new Label
    {
      Text = "Возраст",
      AutoSize = true
    };

    grid.Controls.Add(ageLabel, 0, 4);

    var ageInput = new NumericUpDown
    {
      Minimum = 1,
      Maximum = 120,
      Value = 18,
      Width = 200
    };

    grid.Controls.Add(ageInput, 1, 4);

    var educationLabel = new Label
    {
      Text = "Образование",
      AutoSize = true
    };

    grid.Controls.Add(educationLabel, 0, 5);

    var educationList = new ComboBox
    {
      Width = 200,
      DropDownStyle = ComboBoxStyle.DropDownList,
      DataSource = Enum.GetValues<Education>()
    };

    grid.Controls.Add(educationList, 1, 5);

    var button = new Button
    {
      Text = "Добавить"
    };

    var questionLabel = new Label
    {
      Text = "Пользуетесь ли вы общественным транспортом?",
      AutoSize = true
    };

    var answerPanel = new FlowLayoutPanel
    {
      FlowDirection = FlowDirection.LeftToRight,
      AutoSize = true,
      WrapContents = false
    };

    var yesRadio = new RadioButton
    {
      Text = "Да",
      AutoSize = true,
      Checked = true
    };

    var noRadio = new RadioButton
    {
      Text = "Нет",
      AutoSize = true
    };

    var filtersPanel = new FlowLayoutPanel
    {
      FlowDirection = FlowDirection.LeftToRight,
      AutoSize = true,
      WrapContents = false
    };

    var filterItemAll = new Button
    {
      Text = "Все"
    };

    filtersPanel.Controls.Add(filterItemAll);

    var filterItemYes = new Button
    {
      Text = "Да"
    };

    filtersPanel.Controls.Add(filterItemYes);

    var filterItemNo = new Button
    {
      Text = "Нет"
    };

    filtersPanel.Controls.Add(filterItemNo);

    var resultsTable = new DataGridView
    {
      Width = 720,
      Height = 200,
      ReadOnly = true,
      AllowUserToAddRows = false,
      AllowUserToDeleteRows = false,
      AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    filterItemAll.Click += (sender, e) =>
    {
      currentFilter = ResultFilter.All;
      RefreshTable();
    };

    filterItemNo.Click += (sender, e) =>
    {
      currentFilter = ResultFilter.Negative;
      RefreshTable();
    };

    filterItemYes.Click += (sender, e) =>
    {

      currentFilter = ResultFilter.Positive;
      RefreshTable();
    };

    button.Click += (sender, e) =>
    {
      var errorText = ValidateForm();

      if (errorText != null)
      {
        MessageBox.Show(
          errorText,
          "Ошибка валидации",
          MessageBoxButtons.OK,
          MessageBoxIcon.Warning
        );
        return;
      }

      Respondent respondent = new Respondent
      {
        LastName = lastNameInput.Text.Trim(),
        FirstName = firstNameInput.Text.Trim(),
        Patronymic = patronymicInput.Text.Trim(),
        Age = (int)ageInput.Value,
        Gender = (Gender)genderList.SelectedItem!,
        Education = (Education)educationList.SelectedItem!
      };


      SurveyResult result = new SurveyResult
      {
        Answer = yesRadio.Checked,
        Question = questionLabel.Text,
        Respondent = respondent,
      };

      manager.AddResult(result);
      RefreshTable();
    };

    resultsTable.Columns.Add("LastName", "Фамилия");
    resultsTable.Columns.Add("FirstName", "Имя");
    resultsTable.Columns.Add("Patronymic", "Отчество");
    resultsTable.Columns.Add("Gender", "Пол");
    resultsTable.Columns.Add("Age", "Возраст");
    resultsTable.Columns.Add("Education", "Образование");
    resultsTable.Columns.Add("Answer", "Ответ");

    RefreshTable();

    answerPanel.Controls.Add(yesRadio);
    answerPanel.Controls.Add(noRadio);

    panel.Controls.Add(grid);
    panel.Controls.Add(questionLabel);
    panel.Controls.Add(answerPanel);
    panel.Controls.Add(button);
    panel.Controls.Add(filtersPanel);
    panel.Controls.Add(resultsTable);

    form.Controls.Add(panel);

    Application.Run(form);

    void RefreshTable()
    {
      switch (currentFilter)
      {
        case ResultFilter.All:
          UpdateTable(resultsTable, manager.GetAllResults());
          break;

        case ResultFilter.Positive:
          UpdateTable(resultsTable, manager.GetPositiveResults());
          break;

        case ResultFilter.Negative:
          UpdateTable(resultsTable, manager.GetNegativeResults());
          break;
      }
    }

    string? ValidateForm()
    {
      if (string.IsNullOrWhiteSpace(lastNameInput.Text))
      {
        return "Введите фамилию";
      }

      if (string.IsNullOrWhiteSpace(firstNameInput.Text))
      {
        return "Введите имя";
      }

      if (string.IsNullOrWhiteSpace(patronymicInput.Text))
      {
        return "Введите отчество";
      }

      return null;
    }
  }
}