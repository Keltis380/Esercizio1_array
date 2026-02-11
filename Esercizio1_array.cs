using System;
using System;
using static System.Console;

namespace Esercizio1array
{
	class Program
	{
		static void Main()
		{
			Write("Quanti numeri vuoi inserire? ");
			int n = int.Parse(ReadLine());

			int[] vettore = new int[n];

			// for utilizzato per leggere i numeri uno a uno
			for (int i = 0; i < n; i++)
			{
				Write("Inserisci il valore " + (i + 1) + ": ");
				vettore[i] = int.Parse(ReadLine());
			}

			int risultato = 1;

			for (int i = 0; i < n; i++)
			{
				for (int j = i + 1; j < n; j++)
				{
					if (vettore[i] == vettore[j])
					{
						risultato = 0;
						break;
					}
				}

				if (risultato == 0) break; // Inutile continuare se ho già trovato un uguale
			}

			WriteLine(risultato);
		}
	}
}
