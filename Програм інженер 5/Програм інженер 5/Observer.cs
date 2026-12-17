using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Програм_інженер_5
{
    public interface IObserver
    {
        void Update(string text, string path);
    }
    public class Subject
    {
        private List <IObserver> observers = new List <IObserver>();
        public void Attach(IObserver observer)
        {
            observers.Add(observer);
        }
        public void Notify(string text, string path)
        {
            foreach (IObserver observer in observers) { observer.Update(text, path); }
        }
    }
    public class MessageObserver : IObserver
    {
        public void Update(string text, string path)
        {
            MessageBox.Show("Введено новий абзац ");
        }
    }
    public class SaveObserver : IObserver
    {
        public void Update(string text, string path)
        {
            File.WriteAllText(path, text);
            MessageBox.Show("Дані у файлі оновлено ");
        }
    }
}
