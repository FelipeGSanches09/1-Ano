#include <stdio.h>
#include <stdlib.h>


int main(int argc, char *argv[]) {
	
	int cont, alu_A, alu_B, alu_C, alu_D;
	float nota;	
	alu_A=0;
	alu_B=0;
	alu_C=0;
	alu_D=0;
	for (cont=1; cont<=10; cont++)
	{
		printf ("Digite a nota de quimica\n");		
		scanf ("%f", &nota);
		if (nota>=0 && nota<=4.9)
		{  
				alu_D=alu_D+1;	
		}
		else
		if (nota>=5 && nota<=6.9)
		{  
				alu_C=alu_C+1;	
		}
		else
		if (nota>=7 && nota<=8.9)
		{  
				alu_B=alu_B+1;	
		}
		else
		if (nota>=9 && nota<=10)
		{  
				alu_A=alu_A+1;	
		}
	}
	printf ("%i tiraram A\n", alu_A);
	printf ("%i tiraram B\n", alu_B);
	printf ("%i tiraram C\n", alu_C);
	printf ("%i tiraram D\n", alu_D);
	return 0;
}
