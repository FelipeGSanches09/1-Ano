#include <stdio.h>
#include <stdlib.h>



int main(int argc, char *argv[]) {
	int cont, por, media_F, filho;
	float maior, media_S, s, aux_S,aux_F;
	maior=0;
	for (cont=1; cont<=200; cont++)
	{
		printf ("Digite o salario\n");
		scanf ("%f", &s); 
		printf ("Digite o numero de filhos\n");
		scanf ("%i", &filho); 
		printf ("%i\n", cont);
		
		aux_S= aux_S+s;
		aux_F= aux_F+filho;
		if (s>maior)
		{
			maior=s;
		}
		if (s<=150)
		{
			por= por+1;
		}
	}
	
	por= (por*100)/200;
	media_S=aux_S/200;
	media_F=aux_F/200;
	printf ("%f e o maior salario", maior);
	printf ("%f e a media de salario", media_S);
	printf ("%i e a media de filhos", media_F);


	return 0;
}
