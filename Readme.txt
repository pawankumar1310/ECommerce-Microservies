### NetCode-Hub (Channel): 
Episode 1 : (https://www.youtube.com/watch?v=L2L_qe-FnUY&t=1714s)
=========
	1. Create WebAPI project
	2. Create class library (eCommerce.sharedLibrary)
	3. Install 
		- JwtBearer package for authentication
		- EntityFrameworkCore
		- EntityFrameworkCore.SqlServer
		- serilog.AspNetCore for logging, debuging.
	4. Create Response class in Response Folder
	5. Create LogException class in Logs Folder
	6. Create IGenericInterface in Interfaces Folder
	7. Create GlobalException and ListenToOnlyApiGateway middleware in Middlewares Folder
	8. Create JWTAuthenticationScheme and SharedServiceContainer class in DependencyInjection Folder

Episode 2 :
CLEAN Architecture :
	1. Application Layer
		- DTOs
		- Interfaces
	2. Domain Layer
		- Entities
	3. Infrastructure Layer
		- Implement Interfaces
		- Repository 
		- Service
		- Database Logic
	4. Presentation Layer
		- Controllers
		- WebAPI
		- No Business logic here

	9. Creating Product API