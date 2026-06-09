using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MVD_IS.Database
{
    public static class DBHelper
    {
        private static string _connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;Database=MVD_IS;Integrated Security=True;Connect Timeout=30";

        public static SqlConnection GetConnection() => new SqlConnection(_connectionString);

        public static void Initialize()
        {
            using (var conn = new SqlConnection(
                @"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;Connect Timeout=30"))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'MVD_IS') CREATE DATABASE MVD_IS",
                    conn);
                cmd.ExecuteNonQuery();
            }
            CreateTables();
            SeedData();
        }

        private static void Exec(string sql)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                new SqlCommand(sql, conn).ExecuteNonQuery();
            }
        }

        private static int Count(string table)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                return (int)new SqlCommand($"SELECT COUNT(*) FROM {table}", conn).ExecuteScalar();
            }
        }

        private static void CreateTables()
        {
            Exec(@"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Должности' AND xtype='U')
                CREATE TABLE Должности (
                    КодДолжности INT IDENTITY(1,1) PRIMARY KEY,
                    НаименованиеДолжности NVARCHAR(100) NOT NULL,
                    Оклад DECIMAL(10,2) NOT NULL,
                    Обязанности NVARCHAR(500),
                    Требования NVARCHAR(500)
                )");

            Exec(@"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Звания' AND xtype='U')
                CREATE TABLE Звания (
                    КодЗвания INT IDENTITY(1,1) PRIMARY KEY,
                    Наименование NVARCHAR(100) NOT NULL,
                    Надбавка DECIMAL(10,2) NOT NULL,
                    Обязанности NVARCHAR(500),
                    Требования NVARCHAR(500)
                )");

            Exec(@"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Пострадавшие' AND xtype='U')
                CREATE TABLE Пострадавшие (
                    КодПострадавшего INT IDENTITY(1,1) PRIMARY KEY,
                    ФИО NVARCHAR(200) NOT NULL,
                    ДатаРождения DATE,
                    Пол NVARCHAR(10),
                    Адрес NVARCHAR(300)
                )");

            Exec(@"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ВидыПреступлений' AND xtype='U')
                CREATE TABLE ВидыПреступлений (
                    КодВидаПреступления INT IDENTITY(1,1) PRIMARY KEY,
                    Наименование NVARCHAR(200) NOT NULL,
                    Статья NVARCHAR(100),
                    Наказание NVARCHAR(300),
                    Срок INT
                )");

            Exec(@"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Сотрудники' AND xtype='U')
                CREATE TABLE Сотрудники (
                    КодСотрудника INT IDENTITY(1,1) PRIMARY KEY,
                    ФИО NVARCHAR(200) NOT NULL,
                    Возраст INT,
                    Пол NVARCHAR(10),
                    Адрес NVARCHAR(300),
                    Телефон NVARCHAR(20),
                    ПаспортныеДанные NVARCHAR(100),
                    КодДолжности INT REFERENCES Должности(КодДолжности),
                    КодЗвания INT REFERENCES Звания(КодЗвания)
                )");

            Exec(@"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Преступники' AND xtype='U')
                CREATE TABLE Преступники (
                    НомерДела INT IDENTITY(1,1) PRIMARY KEY,
                    ФИО NVARCHAR(200) NOT NULL,
                    ДатаРождения DATE,
                    Пол NVARCHAR(10),
                    Адрес NVARCHAR(300),
                    КодВидаПреступления INT REFERENCES ВидыПреступлений(КодВидаПреступления),
                    КодПострадавшего INT REFERENCES Пострадавшие(КодПострадавшего),
                    Состояние NVARCHAR(50),
                    КодСотрудника INT REFERENCES Сотрудники(КодСотрудника)
                )");
        }

        private static void SeedData()
        {
            if (Count("Должности") > 0) return;

            Exec(@"INSERT INTO Должности (НаименованиеДолжности, Оклад, Обязанности, Требования) VALUES
                (N'Следователь', 45000, N'Расследование уголовных дел, сбор доказательств', N'Высшее юридическое образование, стаж от 3 лет'),
                (N'Оперуполномоченный', 40000, N'Оперативно-розыскные мероприятия, задержание подозреваемых', N'Высшее образование, физическая подготовка'),
                (N'Участковый инспектор', 35000, N'Охрана общественного порядка, профилактическая работа', N'Среднее специальное образование'),
                (N'Криминалист', 50000, N'Экспертиза вещественных доказательств, работа с уликами', N'Высшее образование по специальности'),
                (N'Начальник отдела', 70000, N'Руководство отделом, координация работы сотрудников', N'Высшее юридическое образование, стаж от 10 лет')");

            Exec(@"INSERT INTO Звания (Наименование, Надбавка, Обязанности, Требования) VALUES
                (N'Лейтенант', 5000, N'Выполнение приказов, дежурство', N'Окончание высшего учебного заведения МВД'),
                (N'Старший лейтенант', 7000, N'Руководство малой группой, патрулирование', N'Стаж в звании лейтенант от 2 лет'),
                (N'Капитан', 10000, N'Управление подразделением, разработка операций', N'Стаж от 5 лет, переаттестация'),
                (N'Майор', 15000, N'Координация оперативной деятельности', N'Стаж от 10 лет, специальная подготовка'),
                (N'Полковник', 25000, N'Стратегическое руководство, представительство', N'Стаж от 20 лет, государственные награды')");

            Exec(@"INSERT INTO Пострадавшие (ФИО, ДатаРождения, Пол, Адрес) VALUES
                (N'Петров Иван Сергеевич', '1985-03-12', N'М', N'г. Москва, ул. Ленина, д. 10, кв. 5'),
                (N'Сидорова Мария Николаевна', '1990-07-25', N'Ж', N'г. Москва, ул. Пушкина, д. 3, кв. 12'),
                (N'Козлов Дмитрий Александрович', '1978-11-08', N'М', N'г. Москва, пр. Мира, д. 45, кв. 8'),
                (N'Новикова Елена Владимировна', '1995-01-30', N'Ж', N'г. Москва, ул. Садовая, д. 7, кв. 22'),
                (N'Морозов Алексей Петрович', '1982-06-14', N'М', N'г. Москва, ул. Советская, д. 18, кв. 1')");

            Exec(@"INSERT INTO ВидыПреступлений (Наименование, Статья, Наказание, Срок) VALUES
                (N'Кража', N'Ст. 158 УК РФ', N'Лишение свободы или штраф', 5),
                (N'Мошенничество', N'Ст. 159 УК РФ', N'Лишение свободы до 10 лет', 10),
                (N'Грабёж', N'Ст. 161 УК РФ', N'Лишение свободы до 7 лет', 7),
                (N'Разбой', N'Ст. 162 УК РФ', N'Лишение свободы до 15 лет', 15),
                (N'Хулиганство', N'Ст. 213 УК РФ', N'Обязательные работы или лишение свободы до 5 лет', 5)");

            Exec(@"INSERT INTO Сотрудники (ФИО, Возраст, Пол, Адрес, Телефон, ПаспортныеДанные, КодДолжности, КодЗвания) VALUES
                (N'Иванов Александр Николаевич', 35, N'М', N'г. Москва, ул. Тверская, д. 5, кв. 10', N'+7(495)111-22-33', N'4510 123456', 1, 1),
                (N'Смирнова Ольга Павловна', 28, N'Ж', N'г. Москва, ул. Арбат, д. 12, кв. 7', N'+7(495)222-33-44', N'4511 234567', 2, 1),
                (N'Фёдоров Михаил Иванович', 42, N'М', N'г. Москва, ул. Новый Арбат, д. 8', N'+7(495)333-44-55', N'4512 345678', 3, 3),
                (N'Кузнецова Наталья Сергеевна', 31, N'Ж', N'г. Москва, ул. Полянка, д. 3, кв. 15', N'+7(495)444-55-66', N'4513 456789', 4, 2),
                (N'Попов Андрей Викторович', 38, N'М', N'г. Москва, пр. Ленинский, д. 20', N'+7(495)555-66-77', N'4514 567890', 1, 2),
                (N'Соколова Татьяна Юрьевна', 45, N'Ж', N'г. Москва, ул. Маросейка, д. 6, кв. 3', N'+7(495)666-77-88', N'4515 678901', 5, 4),
                (N'Морозов Сергей Дмитриевич', 29, N'М', N'г. Москва, ул. Кирова, д. 14, кв. 2', N'+7(495)777-88-99', N'4516 789012', 2, 1),
                (N'Волкова Инна Аркадьевна', 36, N'Ж', N'г. Москва, ул. Профсоюзная, д. 9', N'+7(495)888-99-00', N'4517 890123', 3, 2),
                (N'Новиков Павел Алексеевич', 50, N'М', N'г. Москва, ул. Остоженка, д. 11, кв. 20', N'+7(495)999-00-11', N'4518 901234', 5, 5),
                (N'Зайцева Людмила Фёдоровна', 33, N'Ж', N'г. Москва, ул. Цветной бульвар, д. 4', N'+7(495)000-11-22', N'4519 012345', 4, 3)");

            Exec(@"INSERT INTO Преступники (ФИО, ДатаРождения, Пол, Адрес, КодВидаПреступления, КодПострадавшего, Состояние, КодСотрудника) VALUES
                (N'Громов Виктор Александрович', '1988-04-15', N'М', N'г. Москва, ул. Кирова, д. 5, кв. 18', 1, 1, N'Задержан', 1),
                (N'Лебедева Анастасия Игоревна', '1992-09-22', N'Ж', N'г. Москва, ул. Речная, д. 3, кв. 44', 2, 2, N'Под следствием', 2),
                (N'Орлов Константин Петрович', '1979-12-01', N'М', N'г. Москва, пр. Вернадского, д. 10', 3, 3, N'Осуждён', 3),
                (N'Семёнова Ирина Борисовна', '1995-06-17', N'Ж', N'г. Москва, ул. Южная, д. 22, кв. 9', 4, 4, N'В розыске', 4),
                (N'Тихонов Максим Геннадьевич', '1983-02-28', N'М', N'г. Москва, ул. Строителей, д. 7', 1, 5, N'Оправдан', 5),
                (N'Дмитриева Светлана Олеговна', '1991-08-10', N'Ж', N'г. Москва, ул. Лесная, д. 15, кв. 3', 5, 1, N'Задержан', 6),
                (N'Захаров Иван Михайлович', '1975-03-05', N'М', N'г. Москва, пр. Победы, д. 33, кв. 11', 2, 2, N'Осуждён', 7),
                (N'Белова Юлия Станиславовна', '1997-11-19', N'Ж', N'г. Москва, ул. Горького, д. 2, кв. 6', 3, 3, N'Под следствием', 8),
                (N'Комаров Роман Викторович', '1986-07-07', N'М', N'г. Москва, ул. Октябрьская, д. 8', 4, 4, N'В розыске', 9),
                (N'Павлова Екатерина Андреевна', '1993-05-25', N'Ж', N'г. Москва, ул. Сиреневая, д. 1, кв. 30', 5, 5, N'Задержан', 10)");
        }

        public static DataTable Query(string sql, params SqlParameter[] pars)
        {
            var dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(sql, conn);
                if (pars != null) cmd.Parameters.AddRange(pars);
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public static void Execute(string sql, params SqlParameter[] pars)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(sql, conn);
                if (pars != null) cmd.Parameters.AddRange(pars);
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable GetAll(string table) =>
            Query($"SELECT * FROM {table} ORDER BY 1");

        public static DataTable GetPositions() =>
            Query("SELECT КодДолжности, НаименованиеДолжности, Оклад, Обязанности, Требования FROM Должности ORDER BY КодДолжности");

        public static DataTable GetRanks() =>
            Query("SELECT КодЗвания, Наименование, Надбавка, Обязанности, Требования FROM Звания ORDER BY КодЗвания");

        public static DataTable GetCrimeTypes() =>
            Query("SELECT КодВидаПреступления, Наименование, Статья, Наказание, Срок FROM ВидыПреступлений ORDER BY КодВидаПреступления");

        public static DataTable GetVictims() =>
            Query("SELECT КодПострадавшего, ФИО, ДатаРождения, Пол, Адрес FROM Пострадавшие ORDER BY КодПострадавшего");

        public static DataTable GetEmployees() =>
            Query(@"SELECT КодСотрудника, ФИО, Возраст, Пол, Адрес, Телефон, ПаспортныеДанные, КодДолжности, КодЗвания FROM Сотрудники ORDER BY КодСотрудника");

        public static DataTable GetCriminals() =>
            Query(@"SELECT НомерДела, ФИО, ДатаРождения, Пол, Адрес, КодВидаПреступления, КодПострадавшего, Состояние, КодСотрудника FROM Преступники ORDER BY НомерДела");

        public static DataTable GetHRDepartment(int? positionId = null, int? rankId = null)
        {
            var where = "WHERE 1=1";
            if (positionId.HasValue) where += $" AND с.КодДолжности = {positionId}";
            if (rankId.HasValue) where += $" AND с.КодЗвания = {rankId}";
            return Query($@"
                SELECT с.КодСотрудника, с.ФИО, с.Возраст, с.Пол, с.Адрес, с.Телефон,
                    д.НаименованиеДолжности AS Должность, д.Оклад,
                    д.Обязанности AS ОбязанностиДолжности,
                    з.Наименование AS Звание, з.Надбавка,
                    д.Оклад + з.Надбавка AS ИтоговаяЗарплата
                FROM Сотрудники с
                INNER JOIN Должности д ON с.КодДолжности = д.КодДолжности
                INNER JOIN Звания з ON с.КодЗвания = з.КодЗвания
                {where}
                ORDER BY с.КодСотрудника");
        }

        public static DataTable GetCriminalsQuery(int? crimeTypeId = null, string status = null)
        {
            var where = "WHERE 1=1";
            if (crimeTypeId.HasValue) where += $" AND п.КодВидаПреступления = {crimeTypeId}";
            if (!string.IsNullOrEmpty(status)) where += $" AND п.Состояние = N'{status}'";
            return Query($@"
                SELECT п.НомерДела, п.ФИО AS ФИОПреступника, п.ДатаРождения, п.Пол, п.Адрес,
                    в.Наименование AS ВидПреступления, в.Статья, в.Наказание,
                    пс.ФИО AS ФИОПострадавшего, пс.Адрес AS АдресПострадавшего,
                    с.ФИО AS ФИОСотрудника, п.Состояние
                FROM Преступники п
                INNER JOIN ВидыПреступлений в ON п.КодВидаПреступления = в.КодВидаПреступления
                INNER JOIN Пострадавшие пс ON п.КодПострадавшего = пс.КодПострадавшего
                INNER JOIN Сотрудники с ON п.КодСотрудника = с.КодСотрудника
                {where}
                ORDER BY п.НомерДела");
        }
    }
}
