#include <stdio.h>
#include <stdlib.h>
int main(int argc, char *argv[]) {
	int a[5],b[5],c[5],d[15],maior ,pos,cont,x;
	printf("Digite 5 valores para A: \n");
	for (cont=0; cont <= 4; cont++){
		scanf ("%d",&a[cont]);
		
				
	}
	printf("Digite 5 valores para B: \n");
	for (cont=0; cont <= 4; cont++){
		scanf ("%d",&b[cont]);	
				
	}
	printf("Digite 5 valores para C: \n");
	for (cont=0; cont <= 4; cont++){
		scanf ("%d",&c[cont]);	
				
	}
	x=0;
	for (cont=0; cont <= 4; cont++){
		d[x] = a[cont];	
		x = x+1;
				
	}
	for (cont=0; cont <= 4; cont++){
		d[x] = b[cont];	
		x = x+1;
				
	}
	for (cont=0; cont <= 4; cont++){
		d[x] = c[cont];	
		x = x+1;
				
	}

	for (cont=0; cont <= 14; cont++){
		printf("O valor que voce  digitou: %d\n",d[cont]);				
	}
	
	
	return 0;
}

