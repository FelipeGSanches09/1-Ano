#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[]) {
	int n[4][4], r[4], cont1, cont2;
	
	for(cont1=0; cont1 < 4; cont1++){
		for (cont2=0;cont2<4;cont2++){
			printf("Digite valores ;}");
			scanf("%i",&n[cont1][cont2]);
			r[cont1]=1;
		}
	}
	
		
	for(cont1=0; cont1 < 4; cont1++){
		for (cont2=0;cont2<4;cont2++){
	    	r[cont1]=r[cont1]*n[cont1][cont2];
		}
	}
	
	for(cont1=0; cont1 < 4; cont1++){
		
	    	printf("Resultado = %i\n", r[cont1]);
		
	}
	
	
	return 0;
}

