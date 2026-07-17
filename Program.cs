List<string> Tasks = new List<string>();

int selectedOption = 0;

do
{
    selectedOption = DisplayMainMenu();

    if ((Menu)selectedOption == Menu.Add)
    {
        DisplayAddTaskMenu();
    }
    else if ((Menu)selectedOption == Menu.Remove)
    {
        DisplayRemoveTaskMenu();
    }
    else if ((Menu)selectedOption == Menu.List)
    {
        DisplayPendingTasksMenu();
    }

} while ((Menu)selectedOption != Menu.Exit);


/// <summary>
/// Displays the main menu.
/// </summary>
/// <returns>Returns the selected option.</returns>
int DisplayMainMenu()
{
    Console.WriteLine("----------------------------------------");
    Console.WriteLine("Ingrese la opción a realizar:");
    Console.WriteLine("1. Nueva tarea");
    Console.WriteLine("2. Remover tarea");
    Console.WriteLine("3. Tareas pendientes");
    Console.WriteLine("4. Salir");

    string userInput = Console.ReadLine();

    return Convert.ToInt32(userInput);
}

void DisplayRemoveTaskMenu()
{
    try
    {
        Console.WriteLine("----------------------------------------");

        DisplayTaskList();

        Console.WriteLine("----------------------------------------");

        Console.WriteLine("Ingrese el número de la tarea a remover:");

        string userInput = Console.ReadLine();

        Console.WriteLine("----------------------------------------");

        int taskIndexToRemove = Convert.ToInt32(userInput) - 1;

        if (taskIndexToRemove > (Tasks.Count - 1) || taskIndexToRemove < 0)
            Console.WriteLine("Numero de tarea seleccionado no es valido");
        else
        {
            if (taskIndexToRemove > -1 && Tasks.Count > 0)
            {
                string taskName = Tasks[taskIndexToRemove];
                Tasks.RemoveAt(taskIndexToRemove);
                Console.WriteLine($"La Tarea {userInput} fue eliminada");
            }
        }

    }
    catch (Exception)
    {
        Console.WriteLine("Ha ocurrido un error al eliminar la tarea");
    }
}

void DisplayAddTaskMenu()
{
    try
    {
        Console.WriteLine("Ingrese el nombre de la tarea:");

        string taskName = Console.ReadLine();

        Tasks.Add(taskName);

        Console.WriteLine("Tarea registrada");
    }
    catch (Exception)
    {
        Console.WriteLine("Ocurrió un error al registrar la tarea.");
    }
}

void DisplayTaskList()
{
    int taskIndex = 1; Tasks.ForEach(task =>
    {
        Console.WriteLine($"{taskIndex}. {task}"); taskIndex++;
    });
}

void DisplayPendingTasksMenu()
{
    if (Tasks?.Count > 0)
    {
        Console.WriteLine("----------------------------------------");

        DisplayTaskList();

        Console.WriteLine("----------------------------------------");
    }
    else
    {
        Console.WriteLine("No hay tareas por realizar");
    }
}


public enum Menu
{
    Add = 1,
    Remove = 2,
    List = 3,
    Exit = 4
}
