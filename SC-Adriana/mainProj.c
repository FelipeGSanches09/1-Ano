#include <stdio.h>
#include <stdlib.h>
#include <unistd.h>


int main(int argc, char *argv[]) {
	
	
	int qtdP, cont1, cont2, aux = 0;
	
	float Tatua = 0;
	
	printf ("Digite a quantidade de processos\n");
	scanf ("%i", &qtdP);
	
	float processos[qtdP], Tchega[qtdP], Texe[qtdP], Tespera[qtdP], Tretorno[qtdP], Tmedioesp= 0, Tmedioret = 0, Tocioso = 0, Ttotal = 0;
	
	int ordem[qtdP];
	
	for (cont1 = 0; cont1 < qtdP; cont1++){
		
		processos[cont1] = cont1;
		printf ("\nDigite o tempo de chegada do %i processo\n", cont1 + 1);
		scanf ("%f", &Tchega[cont1]);
		
		printf ("\nDigite o tempo de execucao do %i processo\n", cont1 + 1);
		scanf ("%f", &Texe[cont1]);	
		ordem[cont1] = cont1;	
		
	}
	
	for (cont1 = 0; cont1 < qtdP - 1; cont1++) {
		
		for (cont2 = cont1 + 1; cont2 < qtdP; cont2++) {
			
			if (Tchega[ordem[cont1]] > Tchega[ordem[cont2]]) {
				
				int temp = ordem[cont1];
				
				ordem[cont1] = ordem[cont2];
				
				ordem[cont2] = temp;
				
			}
			
		}
		
	}
	
	for (cont1 = 0; cont1  < qtdP; cont1++){
		
		printf ("\nExecutando %i processo\n", ordem[cont1] + 1);
		
		sleep ((int)Texe[ordem[cont1]]);
		
		if (Texe[ordem[cont1]] < Tchega[ordem[cont1 + 1]]){
			
			printf ("\nEsperando novo processo");
			
		}
				
	}
	

	for (cont1 = 0; cont1 < qtdP; cont1++){
		
		if (Tatua < Tchega[ordem[cont1]]){
			
			Tocioso += Tchega[ordem[cont1]] - Tatua;
			
			Tatua = Tchega[ordem[cont1]];
			
		}
		
		
		Tespera[ordem[cont1]]= Tatua - Tchega[ordem[cont1]];
		
		Tatua += Texe[ordem[cont1]];
		
		Tretorno[ordem[cont1]] = Tatua - Tchega[ordem[cont1]];
		
		Tmedioesp += Tespera[ordem[cont1]];
		
		Tmedioret += Tretorno[ordem[cont1]];
		
		
	}
	Ttotal = Tatua;
	
	
	printf ("\n Resultados em ordem de chegada");
		
	for (cont1= 0; cont1 < qtdP; cont1++){
		
		printf ("\nProcesso : %i\n", ordem[cont1] + 1);
		
		printf ("Tempo de chegada = %.2f\n", Tchega[ordem[cont1]]);
		printf ("Tempo de execucao = %.2f\n", Texe[ordem[cont1]]);
		printf ("Tempo de espera = %.2f\n", Tespera[ordem[cont1]]);
		printf ("Tempo de retorno = %.2f\n\n", Tretorno[ordem[cont1]]);
		
	}
	
	printf ("Tempo CPU ociosa = %.2f\n", Tocioso);
	printf ("Tempo Total = %.2f\n ", Ttotal);
	printf ("Tempo medio de espera = %.2f\n", Tmedioesp / qtdP);
	printf ("Tempo medio de retorno = %.2f\n ", Tmedioret / qtdP);
	printf ("Tempo medio por processo = %.2f", Ttotal / qtdP);
	
	return 0;
}
