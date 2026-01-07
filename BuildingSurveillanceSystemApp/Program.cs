namespace BuildingSurveillanceSystemApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();

            SecuritySurveillanceHub securitySurveillanceHub = new SecuritySurveillanceHub();

            EmployeeNotify employeeNotify = new EmployeeNotify(new Employee
            {
                Id = 1,
                FirstName = "Bob",
                LastName = "Jones",
                JobTitle = "Dev Manager"
            });
            EmployeeNotify employeeNotify2 = new EmployeeNotify(new Employee
            {
                Id = 2,
                FirstName = "Dave",
                LastName = "Kendal",
                JobTitle = "Chief Info Officer"
            });

            SecurityNotify securityNotify = new SecurityNotify();

            employeeNotify.Subscribe(securitySurveillanceHub);
            employeeNotify2.Subscribe(securitySurveillanceHub);
            securityNotify.Subscribe(securitySurveillanceHub);


            securitySurveillanceHub.ConfirmExternalVisitorEnteringBuilding(1, "Andrew", "Jackson", "The Company", "Contractor", DateTime.Parse("1 June 2025, 11:11"), 1);
            securitySurveillanceHub.ConfirmExternalVisitorEnteringBuilding(2, "Jane", "David", "BB Company", "Intern", DateTime.Parse("1 June 2025, 10:22"), 2);


            employeeNotify.UnSubscribe();

            securitySurveillanceHub.ConfirmExternalVisistorExitBuilding(1, DateTime.Parse("1 June 2025, 13:33"));
            securitySurveillanceHub.ConfirmExternalVisistorExitBuilding(2, DateTime.Parse("1 June 2025, 14:44"));

            securitySurveillanceHub.BuildEntryCutoffTime();

            Console.ReadKey();

        }
    }

    public class Employee : IEmployee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string JobTitle { get; set; }
    }

    public interface IEmployee
    {
        int Id { get; set; }
        string FirstName { get; set; }
        string LastName { get; set; }
        string JobTitle { get; set; }

    }

    public abstract class Observer : IObserver<ExternalVisitor>
    {

        IDisposable _cancelation;
        protected List<ExternalVisitor> _externalVisitors = new List<ExternalVisitor>();

        public abstract void OnCompleted();

        public abstract void OnError(Exception error);

        public abstract void OnNext(ExternalVisitor value);

        public void Subscribe(IObservable<ExternalVisitor> provider)
        {
            _cancelation = provider.Subscribe(this);
        }

        public void UnSubscribe()
        {
            _cancelation.Dispose();
            _externalVisitors.Clear();
        }
    }

    public class SecurityNotify : Observer
    {

        public override void OnCompleted()
        {
            string heading = $"Security Daily Visitor's Report";

            Console.WriteLine($"\n{heading}\n{new string('-', heading.Length)}\n");

            foreach (var externalVisitor in _externalVisitors)
            {
                externalVisitor.InBuilding = false;
                Console.WriteLine($"{externalVisitor.Id.ToString().PadRight(6)}{externalVisitor.FirstName.PadRight(15)}{externalVisitor.LastName.PadRight(15)}{externalVisitor.EntryDateTime.ToString("dd MM yyyy hh:mm:ss tt").PadRight(25)}{externalVisitor.ExitDateTime.ToString("dd MM yyyy hh:mm:ss tt").PadRight(25)}");
            }
            Console.WriteLine("\n\n");
        }

        public override void OnError(Exception error)
        {
            throw new NotImplementedException();
        }

        public override void OnNext(ExternalVisitor value)
        {
            var externalVisitor = value;

            var externalVisitorListItem = _externalVisitors.FirstOrDefault(e => e.Id == externalVisitor.Id);

            
            if (externalVisitorListItem == null)
            {
                _externalVisitors.Add(externalVisitor);

                OutputFormatter.ChangeOutputTheme(OutputFormatter.TextOutputTheme.Security);
                Console.WriteLine($"Security Notification. Visistor id {externalVisitor.Id}, FirstName({externalVisitor.FirstName}), LastName({externalVisitor.LastName}), entered the building, DateTime({externalVisitor.EntryDateTime.ToString("dd MM YYYY hh:mm:ss tt")}).\n");
                OutputFormatter.ChangeOutputTheme(OutputFormatter.TextOutputTheme.Normal);
            }
            else
            {
                if (externalVisitor.InBuilding == false)
                {
                    externalVisitorListItem.InBuilding = false;
                    externalVisitorListItem.ExitDateTime = externalVisitor.ExitDateTime;

                    Console.WriteLine($"Security Notification. Visistor id {externalVisitor.Id}, FirstName({externalVisitor.FirstName}), LastName({externalVisitor.LastName}), exited the building, DateTime({externalVisitor.ExitDateTime.ToString("dd MM YYYY hh:mm:ss tt")}).\n");
                }
            }
            
        }

    }

    public class EmployeeNotify : Observer
    {
        IEmployee _employee = null;

        public EmployeeNotify(IEmployee employee)
        {
            _employee = employee;
        }
        public override void OnCompleted()
        {
            string heading = $"{_employee.FirstName} {_employee.LastName} Daily Visitor's Report" ;

            Console.WriteLine($"\n{heading}\n{new string('-', heading.Length)}\n");

            foreach (var externalVisitor in _externalVisitors)
            {
                externalVisitor.InBuilding = false;
                Console.WriteLine($"{externalVisitor.Id.ToString().PadRight(6)}{externalVisitor.FirstName.PadRight(15)}{externalVisitor.LastName.PadRight(15)}{externalVisitor.EntryDateTime.ToString("dd MM yyyy hh:mm:ss tt").PadRight(25)}{externalVisitor.ExitDateTime.ToString("dd MM yyyy hh:mm:ss tt").PadRight(25)}");
            }
            Console.WriteLine("\n\n");
        }

        public override void OnError(Exception error)
        {
            throw new NotImplementedException();
        }

        public override void OnNext(ExternalVisitor value)
        {
            var externalVisitor = value;

            
            if (externalVisitor.EmployeeContactId == _employee.Id)
            {
                var externalVisitorListItem = _externalVisitors.FirstOrDefault(e => e.Id == externalVisitor.Id);

                if (externalVisitorListItem == null)
                {
                    _externalVisitors.Add(externalVisitor);
                    OutputFormatter.ChangeOutputTheme(OutputFormatter.TextOutputTheme.Employee);
                    Console.WriteLine($"{_employee.FirstName} {_employee.LastName} your visitor has arrived. Visistor id {externalVisitor.Id}, FirstName({externalVisitor.FirstName}), LastName({externalVisitor.LastName}), entered the building, DateTime({externalVisitor.EntryDateTime.ToString("dd MM YYYY hh:mm:ss tt")}).\n");
                    OutputFormatter.ChangeOutputTheme(OutputFormatter.TextOutputTheme.Normal);
                }
                else
                {
                    if (externalVisitor.InBuilding == true)
                    {
                        externalVisitorListItem.InBuilding = false;
                        externalVisitorListItem.ExitDateTime = externalVisitor.ExitDateTime;
                    }
                }
            }
        }

    }


    public class UnSubcriber<ExternalVisitor> : IDisposable
    {
        private List<IObserver<ExternalVisitor>> _observers;
        private IObserver<ExternalVisitor> _observer;

        public UnSubcriber(List<IObserver<ExternalVisitor>> observers, IObserver<ExternalVisitor> observer)
        {
            _observers = observers;
            _observer = observer;
        }

        public void Dispose()
        {
            if (_observers.Contains(_observer))
            {
                _observers.Remove(_observer);
            }
        }
    }

    public class SecuritySurveillanceHub : IObservable<ExternalVisitor>
    {
        private List<ExternalVisitor> _externalVisitors;
        private List<IObserver<ExternalVisitor>> _observers;

        public SecuritySurveillanceHub()
        {
            _externalVisitors = new List<ExternalVisitor>();
            _observers = new List<IObserver<ExternalVisitor>>();
        }
        public IDisposable Subscribe(IObserver<ExternalVisitor> observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);                    
            }

            foreach (var externalVisitor in _externalVisitors)
            {
                observer.OnNext(externalVisitor);
            }


            return new UnSubcriber<ExternalVisitor>(_observers, observer);

        }


        public void ConfirmExternalVisitorEnteringBuilding(int id, string fName, string lName, string companyName, string jobTitle, DateTime entryDateTime, int employeeContactId)
        {
            ExternalVisitor externalVisitor = new ExternalVisitor
            {
                Id = id,
                FirstName = fName,
                LastName = lName,
                CompanyName = companyName,
                JobTitle = jobTitle,
                EntryDateTime = entryDateTime,
                InBuilding = true,
                EmployeeContactId = employeeContactId
            };

            _externalVisitors.Add(externalVisitor);

            foreach (var observer in _observers)
            {
                observer.OnNext(externalVisitor);
            }
        }

        public void ConfirmExternalVisistorExitBuilding(int extrenalVisitorId, DateTime exitDateTime)
        {
            var externalVisitor = _externalVisitors.FirstOrDefault(e => e.Id == extrenalVisitorId);

            if (externalVisitor != null)
            {
                externalVisitor.ExitDateTime = exitDateTime;
                externalVisitor.InBuilding = false;

                foreach (var observer in _observers)
                {
                    observer.OnNext(externalVisitor);
                }
            }
        }

        public void BuildEntryCutoffTime()
        {
            if (_externalVisitors.Where(e => e.InBuilding == true).ToList().Count() == 0)
            {
                foreach (var observer in _observers)
                {
                    observer.OnCompleted();
                }
            }
        }
    }

    public static class OutputFormatter
    {
        public enum TextOutputTheme
        {
            Security,
            Employee,
            Normal
        }

        public static void ChangeOutputTheme( TextOutputTheme textOutputTheme)
        {
            switch (textOutputTheme)
            {
                case TextOutputTheme.Security:
                    Console.BackgroundColor = ConsoleColor.DarkMagenta;
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case TextOutputTheme.Employee:
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case TextOutputTheme.Normal:
                    Console.ResetColor();
                    break;

                default:
                    break;
            }
        }
    }

    public class ExternalVisitor
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string CompanyName { get; set; }
        public string JobTitle { get; set; }
        public DateTime EntryDateTime { get; set; }
        public DateTime ExitDateTime { get; set; }

        public bool InBuilding { get; set; }
        public int EmployeeContactId { get; set; }
    }

}
