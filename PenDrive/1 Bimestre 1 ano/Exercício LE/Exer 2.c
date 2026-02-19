#include <stdio.h>
#include <stdlib.h>



int main(int argc, char *argv[]) {
 int idade;
	
	printf ("Digite sua idade:\n");
	scanf ("%i",&idade);
	
	if (idade<16)
	{
		printf ("Nao e eleitor\n");
		
	}	
	else
	
	if ((idade>= 18) &&(idade<65))
	{
		
		printf ("Voto obrigatorio\n");
	 
	}
	else
	if (((idade>=16) && (idade<18) || (idade>65)))
	{
		printf ("Voto facultativo");
	}




	return 0;
}
