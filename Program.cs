
int[] tab = new int[100];
Random random = new Random();
for (int i = 0; i < tab.Length; i++)
    tab[i] = random.Next();
printTab(tab);
bubleSort(tab);
printTab(tab);
void bubleSort(int[] t)
{
    bool b= true;
   while(b)
      {
       b= false;
        for (int i = 0; i < t.Length - 1; i++)
            if (t[i + 1] > t[i])
            {
                swap(ref t[i], ref t[i + 1]);
                b= true;
            }
      }
}
void swap(ref int x,ref int y)
{
    int temp;
    temp = x; x = y; y = temp;
}
void printTab(int[] t)
{
    for(int i = 0; i < t.Length; i++)
        Console.Write(t[i] + " ");
    Console.WriteLine();//Nawet dodanie komentarza jest uznawane jako zmana plku, więc nie można tego zrobić bez zmiany daty modyfikacji.";
}