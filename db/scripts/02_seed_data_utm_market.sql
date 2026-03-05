/*
==============================================================================
DATOS SEMILLA (SEEDING) - PRODUCTOS UTM MARKET 2025
Autor: Senior Database Architect
Fecha: 2025-02-27
DescripciÃ³n: Carga de 250 productos de alta rotaciÃ³n (Mercado Mexicano).
Motor: Microsoft SQL Server 2022 Express
==============================================================================
*/

USE [develop-utm-cbjd];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
BEGIN TRY
    PRINT 'Iniciando proceso de seeding para [dbo].[Producto]...';

    -- 1. Limpieza de datos previa (Idempotencia)
    -- Nota: Se usa DELETE en lugar de TRUNCATE por si existen FKs activas.
    DELETE FROM dbo.DetalleVenta;
    DELETE FROM dbo.Producto;
    
    -- Reiniciar el contador de identidad
    DBCC CHECKIDENT ('dbo.Producto', RESEED, 0);

    -- 2. Habilitar inserciÃ³n manual de IDs
    SET IDENTITY_INSERT dbo.Producto ON;

    PRINT 'Insertando registros (Lote 1: Refrescos)...';
INSERT INTO dbo.Producto (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES 
(1, 'Coca-Cola Original 600ml', '7501055300075', 'Coca-Cola', 19.50, 100),
(2, 'Coca-Cola Sin Azúcar 600ml', '7501055303755', 'Coca-Cola', 18.00, 80),
(3, 'Pepsi Black 600ml', '7501031311682', 'Pepsi', 17.50, 90),
(4, 'Jarrito de Vidrio Mandarina 600ml', '7501071100314', 'Jarritos', 15.00, 120),
(5, 'Sidral Mundet Manzana 600ml', '7501055305346', 'Mundet', 18.50, 75),
(6, 'Sprite Limón 600ml', '7501055300587', 'Sprite', 17.50, 60),
(7, 'Fanta Naranja 600ml', '7501055302307', 'Fanta', 17.50, 60),
(8, 'Fresca Toronja 600ml', '7501055300563', 'Fresca', 17.50, 55),
(9, 'Peñafiel Agua Mineral 600ml', '7501074011037', 'Peñafiel', 16.00, 150),
(10, 'Topo Chico Agua Mineral 355ml', '7501055310654', 'Topo Chico', 22.00, 40),
(11, 'Red Bull Energy Drink 250ml', '9002490100070', 'Red Bull', 48.00, 30),
(12, 'Monster Energy Original 473ml', '070847012475', 'Monster', 45.00, 35),
(13, 'Gatorade Ponche de Frutas 600ml', '7501031302826', 'Gatorade', 28.00, 50),
(14, 'Powerade Mora Azul 600ml', '7501055310333', 'Powerade', 27.50, 45),
(15, 'Jumex Néctar Durazno 473ml', '7501013121308', 'Jumex', 19.50, 70),
(16, 'Del Valle Pulpy Naranja 400ml', '7501055304912', 'Del Valle', 18.00, 65),
(17, 'Boing Guayaba 500ml Tetra', '7501035201200', 'Boing', 16.50, 85),
(18, 'Squirt Toronja 600ml', '7501074090155', 'Squirt', 18.00, 90),
(19, 'Dr Pepper 600ml', '7501074010108', 'Dr Pepper', 21.00, 40),
(20, 'Mirinda Naranja 600ml', '7501031300013', 'Mirinda', 17.00, 100),
(21, '7Up Limón 600ml', '7501031300105', '7Up', 17.00, 80),
(22, 'Manzanita Sol 600ml', '7501031300266', 'Manzanita Sol', 17.00, 95),
(23, 'Lulú de Vidrio Piña 250ml', '7501035200258', 'Pascual', 10.00, 110),
(24, 'Arizona Green Tea 680ml', '613008713063', 'Arizona', 24.00, 50),
(25, 'Fuze Tea Limón 600ml', '7501055302680', 'Fuze Tea', 19.00, 60),
(26, 'Be Light Jamaica 1.5L', '7501031304554', 'Be Light', 26.00, 40),
(27, 'Bonafont Agua Natural 1L', '7501032331573', 'Bonafont', 16.50, 200),
(28, 'Ciel Agua Purificada 1L', '7501055310883', 'Ciel', 15.50, 180),
(29, 'Levité Pepino Limón 1L', '7501032395636', 'Levité', 21.00, 70),
(30, 'Electrolit Coco 625ml', '7501125131004', 'Electrolit', 32.00, 90),
(31, 'Amper Energy On 473ml', '7501071101885', 'Amper', 20.00, 100),
(32, 'Vive 100 400ml', '7503009778018', 'Vive 100', 16.00, 150),
(33, 'Volt Blue Energy 473ml', '7501125131233', 'Volt', 22.00, 80),
(34, 'Sangría Casera 600ml', '7501055302109', 'Sangría Casera', 19.00, 50),
(35, 'Schweppes Agua Quina 355ml', '7501055301300', 'Schweppes', 19.50, 30),
(36, 'Clamato El Original 473ml', '071464010103', 'Clamato', 28.00, 45),
(37, 'Ades Almendra 946ml', '7501055306329', 'Ades', 52.00, 25),
(38, 'Silk Almendra Sin Azúcar 946ml', '7501032398439', 'Silk', 55.00, 20),
(39, 'Lala Go! Fresa 220g', '7501020516081', 'Lala', 15.00, 60),
(40, 'Yoli Limón 600ml', '7501055311002', 'Yoli', 17.50, 40),
(41, 'Sidral Aga 600ml', '7501071100017', 'Aga', 16.00, 50),
(42, 'Tonicol 600ml', '7501032100018', 'Tonicol', 22.00, 30),
(43, 'Barrilitos Ponche 600ml', '7501074092104', 'Barrilitos', 15.50, 60),
(44, 'Pau Pau Fresa 250ml', '7501013144444', 'Jumex', 8.50, 100),
(45, 'Frutsi Uva 250ml', '7501055301881', 'Frutsi', 9.50, 120),
(46, 'V8 Splash Berry Blend 473ml', '051000147660', 'V8', 24.00, 40),
(47, 'Ocean Spray Cranberry 473ml', '031200020401', 'Ocean Spray', 26.00, 35),
(48, 'Santa Clara Leche Chocolate 250ml', '7501055305100', 'Santa Clara', 18.00, 50),
(49, 'Hershey Milkshake Vainilla 236ml', '7501013123456', 'Hershey', 22.00, 40),
(50, 'Nescafé Ready to Drink Capuccino 281ml', '7501058632616', 'Nescafé', 32.00, 45),
(51, 'Starbucks Frappuccino Mocha 281ml', '7501058635488', 'Starbucks', 55.00, 25),
(52, 'Arizona Fruit Punch 680ml', '613008713056', 'Arizona', 24.00, 40),
(53, 'Bonafont Juizzy Naranja 1L', '7501032331887', 'Bonafont', 22.00, 50),
(54, 'Ciel Exprime Limón 1L', '7501055320103', 'Ciel', 21.00, 60),
(55, 'Peñafiel Twist Limón 600ml', '7501074011235', 'Peñafiel', 18.00, 70),
(56, 'Sprite Zero 600ml', '7501055300594', 'Sprite', 18.00, 40),
(57, 'Fanta Fresa 600ml', '7501055302314', 'Fanta', 18.00, 40),
(58, 'Mundet Manzana Verde 600ml', '7501055305353', 'Mundet', 18.50, 45),
(59, 'Del Valle Néctar de Mango 1L', '7501055304103', 'Del Valle', 32.00, 50),
(60, 'Jumex Unico Fresco Naranja 1L', '7501013155556', 'Jumex', 38.00, 40),
(61, 'Ocean Spray White Cranberry 1L', '031200020500', 'Ocean Spray', 52.00, 15),
(62, 'Pepsi Original 2.5L', '7501031300051', 'Pepsi', 38.00, 60),
(63, 'Coca-Cola Original 2.5L', '7501055300051', 'Coca-Cola', 42.00, 80);
PRINT 'Insertando registros (Lote 2: Botanas)...';
INSERT INTO dbo.Producto (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES 
(64, 'Sabritas Sal 42g', '7501011115620', 'Sabritas', 19.00, 100),
(65, 'Ruffles Queso 50g', '7501011123458', 'Ruffles', 21.00, 90),
(66, 'Doritos Nacho 58g', '7501011130982', 'Doritos', 20.00, 120),
(67, 'Cheetos Torciditos 52g', '7501011145672', 'Cheetos', 16.00, 150),
(68, 'Takis Fuego 65g', '7501030467380', 'Barcel', 19.50, 200),
(69, 'Runners 60g', '7501030461234', 'Barcel', 18.00, 80),
(70, 'Chips Sal de Mar 42g', '7501030465430', 'Barcel', 22.00, 70),
(71, 'Papas Sabritas Adobadas 42g', '7501011115644', 'Sabritas', 19.50, 85),
(72, 'Tostitos Salsa Verde 65g', '7501011130005', 'Tostitos', 21.00, 60),
(73, 'Cacahuates Hot Nuts 50g', '7501030460008', 'Barcel', 15.00, 110),
(74, 'Cacahuates Mafer Salados 65g', '7501011100015', 'Mafer', 25.00, 50),
(75, 'Karate Japones 50g', '7501011100220', 'Sabritas', 14.00, 100),
(76, 'Takis Original 65g', '7501030467397', 'Barcel', 18.50, 90),
(77, 'Crujitos 50g', '7501011140004', 'Sabritas', 17.00, 70),
(78, 'Churrumais 50g', '7501011140011', 'Sabritas', 13.00, 130),
(79, 'Fritos Sal 55g', '7501011110007', 'Sabritas', 16.50, 80),
(80, 'Pake-T-Xo 65g', '7501011150003', 'Sabritas', 28.00, 50),
(81, 'Palomitas ACT II Mantequilla 80g', '7501011100558', 'ACT II', 18.00, 100),
(82, 'Palomitas Sabritas 45g', '7501011100664', 'Sabritas', 19.00, 60),
(83, 'Chicharron de Cerdo Sabritas 35g', '7501011100770', 'Sabritas', 22.00, 40),
(84, 'Pringles Original 40g', '038000138419', 'Pringles', 26.00, 50),
(85, 'Pringles Crema y Cebolla 40g', '038000138433', 'Pringles', 26.00, 45),
(86, 'Takis Blue Heat 65g', '7501030470007', 'Barcel', 20.00, 100),
(87, 'Chips Jalapeño 42g', '7501030465447', 'Barcel', 22.00, 65),
(88, 'Rancheritos 55g', '7501011130012', 'Sabritas', 17.50, 110),
(89, 'Tostitos Flamin Hot 65g', '7501011130029', 'Tostitos', 21.00, 75),
(90, 'Doritos Incognita 58g', '7501011130999', 'Doritos', 20.00, 85),
(91, 'Cheetos Poffs 52g', '7501011145689', 'Cheetos', 16.50, 95),
(92, 'Big Mix Fiesta 65g', '7501030460015', 'Barcel', 24.00, 60),
(93, 'Cacahuates Mafer Enchilados 65g', '7501011100022', 'Mafer', 25.00, 40),
(94, 'Karate Flamin Hot 50g', '7501011100237', 'Sabritas', 15.00, 80),
(95, 'Karameladas 60g', '7501011100336', 'Sabritas', 22.00, 45),
(96, 'Turbos Flamin Hot 65g', '7501011130036', 'Sabritas', 19.50, 70),
(97, 'Chicharron Barcel 35g', '7501030460022', 'Barcel', 21.00, 50),
(98, 'Palomitas Totis Mantequilla 40g', '7501030460039', 'Totis', 12.00, 100),
(99, 'Totis Donitas Sal y Limon 40g', '7501030460046', 'Totis', 10.00, 150),
(100, 'Quesabritas 50g', '7501011140028', 'Sabritas', 18.00, 65),
(101, 'Stax Original 155g', '7501011150010', 'Sabritas', 48.00, 30),
(102, 'Ruffles Flamin Hot 50g', '7501011123465', 'Ruffles', 21.50, 80),
(103, 'Sabritas Flamin Hot 42g', '7501011115651', 'Sabritas', 20.00, 85),
(104, 'Takis Volcano 65g', '7501030470014', 'Barcel', 19.50, 110),
(105, 'Kiwis 50g', '7501030470021', 'Barcel', 18.00, 50),
(106, 'Wavy Sabritas 42g', '7501011115668', 'Sabritas', 19.50, 60),
(107, 'Doritos Dinamita Porthos 65g', '7501011130043', 'Doritos', 21.00, 70),
(108, 'Cheetos Colmillos 52g', '7501011145696', 'Cheetos', 16.50, 100),
(109, 'Churrumais con Limoncitos 50g', '7501011140035', 'Sabritas', 13.50, 120),
(110, 'Fritos Limon y Sal 55g', '7501011110014', 'Sabritas', 17.00, 85),
(111, 'Cacahuates Sabritas Salados 50g', '7501011100244', 'Sabritas', 15.00, 90),
(112, 'Hot Nuts Fuego 50g', '7501030460053', 'Barcel', 16.00, 100),
(113, 'Pringles Pizza 40g', '038000138440', 'Pringles', 26.00, 40);
PRINT 'Insertando registros (Lote 3: Lácteos)...';
INSERT INTO dbo.Producto (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES 
(114, 'Leche Lala Entera 1L', '7501020510010', 'Lala', 27.50, 150),
(115, 'Leche Lala Semidesnatada 1L', '7501020510027', 'Lala', 27.50, 120),
(116, 'Leche Alpura Clásica 1L', '7501015110010', 'Alpura', 27.00, 140),
(117, 'Leche Alpura Deslactosada 1L', '7501015110027', 'Alpura', 29.50, 110),
(118, 'Yoghurt Danone Fresa 125g', '7501032331115', 'Danone', 11.50, 80),
(119, 'Yoghurt Yoplait Batido Fresa 125g', '7501016110019', 'Yoplait', 12.00, 75),
(120, 'Yoghurt Lala Bebible Fresa 220g', '7501020515107', 'Lala', 15.50, 100),
(121, 'Yoghurt Alpura Bebible Fresa 250g', '7501015115107', 'Alpura', 16.00, 90),
(122, 'Queso Panela Lala 400g', '7501020520019', 'Lala', 85.00, 30),
(123, 'Queso Oaxaca Alpura 400g', '7501015120019', 'Alpura', 92.00, 25),
(124, 'Mantequilla Lala con Sal 90g', '7501020530018', 'Lala', 24.00, 60),
(125, 'Crema Alpura 450ml', '7501015130018', 'Alpura', 38.00, 50),
(126, 'Leche Santa Clara Entera 1L', '7501055305117', 'Santa Clara', 32.00, 40),
(127, 'Leche Santa Clara Deslactosada 1L', '7501055305124', 'Santa Clara', 34.00, 35),
(128, 'Yakult 80ml (Paquete 5)', '7501023110019', 'Yakult', 48.00, 50),
(129, 'Chamyto Fresa 80ml', '7501058610010', 'Nestlé', 9.50, 100),
(130, 'Leche Condensada La Lechera 375g', '7501058620019', 'Nestlé', 32.00, 60),
(131, 'Leche Evaporada Carnation Clavel 360g', '7501058630018', 'Nestlé', 26.00, 80),
(132, 'Media Crema Nestlé 190g', '7501058640017', 'Nestlé', 19.50, 70),
(133, 'Danonino Fresa 42g', '7501032331559', 'Danone', 8.50, 120),
(134, 'Activia Ciruela Pasa 225g', '7501032332006', 'Danone', 18.00, 50),
(135, 'Yoplait Griego Natural 145g', '7501016110552', 'Yoplait', 22.00, 40),
(136, 'Queso Philadelphia Barra 190g', '7622210000010', 'Philadelphia', 48.00, 45),
(137, 'Leche Nido Kinder 1+ 800g', '7501058650016', 'Nestlé', 195.00, 15),
(138, 'Yoghurt Lala Griego Fresa 120g', '7501020516005', 'Lala', 19.50, 60),
(139, 'Leche Nutrileche 1L', '7501020510102', 'Lala', 22.00, 200),
(140, 'Leche 19 Hermanos 1L', '7501045110010', '19 Hermanos', 20.00, 150),
(141, 'Yoghurt Vitalinea Sin Azúcar 125g', '7501032333003', 'Danone', 14.00, 40),
(142, 'Petit Suisse Alpura Fresa 45g', '7501015115558', 'Alpura', 7.50, 100),
(143, 'Queso Americano Lala 140g', '7501020520101', 'Lala', 28.00, 80),
(144, 'Mantequilla Gloria con Sal 90g', '7501011100503', 'Gloria', 26.00, 55),
(145, 'Crema Lala 200ml', '7501020530100', 'Lala', 19.00, 90),
(146, 'Danup Fresa 220g', '7501032334000', 'Danone', 16.50, 85),
(147, 'Leche Liconsa Polvo 240g', '7501055300013', 'Liconsa', 15.00, 40),
(148, 'Helado Holanda Vainilla 1L', '7501020540017', 'Holanda', 85.00, 20),
(149, 'Helado Nestlé Chocolate 1L', '7501058660015', 'Nestlé', 82.00, 18),
(150, 'Yoghurt Oikos Natural 150g', '7501032335007', 'Danone', 24.00, 35),
(151, 'Leche Silk Coco 946ml', '7501032398453', 'Silk', 54.00, 25);
PRINT 'Insertando registros (Lote 4: Panadería)...';
INSERT INTO dbo.Producto (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES 
(152, 'Pan Blanco Bimbo Grande 680g', '7501000111202', 'Bimbo', 48.00, 100),
(153, 'Pan Integral Bimbo Grande 680g', '7501000111257', 'Bimbo', 52.00, 80),
(154, 'Gansito Marinela 50g', '7501000112100', 'Marinela', 18.00, 150),
(155, 'Pingüinos Marinela 80g', '7501000112209', 'Marinela', 22.00, 120),
(156, 'Chocotorro Marinela 50g', '7501000112308', 'Marinela', 18.00, 90),
(157, 'Dalmata Marinela 55g', '7501000112407', 'Marinela', 18.00, 85),
(158, 'Submarinos Vainilla 3 pzas', '7501000112506', 'Marinela', 20.00, 70),
(159, 'Barritas Fresa 67g', '7501000112605', 'Marinela', 17.00, 110),
(160, 'Canelitas Marinela 120g', '7501000112704', 'Marinela', 19.50, 100),
(161, 'Principe Marinela 106g', '7501000112803', 'Marinela', 21.00, 95),
(162, 'Triki-Trakes Marinela 100g', '7501000112902', 'Marinela', 19.00, 80),
(163, 'Polvorones Marinela 113g', '7501000113008', 'Marinela', 19.00, 85),
(164, 'Donas Bimbo 4 pzas', '7501000113107', 'Bimbo', 22.00, 60),
(165, 'Conchas Bimbo 2 pzas', '7501000113206', 'Bimbo', 21.00, 50),
(166, 'Mantecadas Bimbo Vainilla 4 pzas', '7501000113305', 'Bimbo', 24.00, 75),
(167, 'Nito Bimbo 62g', '7501000113404', 'Bimbo', 17.50, 130),
(168, 'Pan Tostado Bimbo Clásico 210g', '7501000113503', 'Bimbo', 32.00, 65),
(169, 'Roles de Canela Bimbo con Pasas 2 pzas', '7501000113602', 'Bimbo', 24.00, 45),
(170, 'Medias Noches Bimbo 8 pzas', '7501000113701', 'Bimbo', 38.00, 70),
(171, 'Pan para Hamburguesa Bimbo 8 pzas', '7501000113800', 'Bimbo', 42.00, 60),
(172, 'Galletas Marias Gamesa 170g', '7501000611115', 'Gamesa', 18.00, 200),
(173, 'Galletas Saladitas Gamesa 186g', '7501000611221', 'Gamesa', 22.00, 150),
(174, 'Galletas Chokis Original 63g', '7501000611337', 'Gamesa', 16.50, 120),
(175, 'Galletas Emperador Chocolate 101g', '7501000611443', 'Gamesa', 19.00, 110),
(176, 'Galletas Arcoiris Gamesa 75g', '7501000611559', 'Gamesa', 17.00, 90),
(177, 'Galletas Mamut 44g', '7501000611665', 'Gamesa', 12.00, 140),
(178, 'Galletas Cremax Vainilla 90g', '7501000611771', 'Gamesa', 18.00, 80),
(179, 'Galletas Oreo Original 114g', '7622300000011', 'Oreo', 21.00, 100),
(180, 'Galletas Ritz Original 89g', '7622300000028', 'Ritz', 18.50, 95),
(181, 'Pan de Muerto Mini Bimbo (Temporada)', '7501000114008', 'Bimbo', 15.00, 0),
(182, 'Panqué Marmol Bimbo 250g', '7501000114107', 'Bimbo', 45.00, 40),
(183, 'Bimbuñuelos 4 pzas', '7501000114206', 'Bimbo', 20.00, 60),
(184, 'Colchones Bimbo 6 pzas', '7501000114305', 'Bimbo', 28.00, 45),
(185, 'Donas Espolvoreadas Bimbo 4 pzas', '7501000114404', 'Bimbo', 22.00, 55),
(186, 'Galletas Maravillas Gamesa 116g', '7501000611887', 'Gamesa', 16.00, 85),
(187, 'Galletas Surtido Rico Gamesa 400g', '7501000611993', 'Gamesa', 55.00, 40),
(188, 'Pan Molido Bimbo 175g', '7501000114503', 'Bimbo', 24.00, 70);
PRINT 'Insertando registros (Lote 5: Abarrotes)...';
INSERT INTO dbo.Producto (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES 
(189, 'Aceite Nutrioli 850ml', '7501006500010', 'Nutrioli', 45.00, 100),
(190, 'Arroz SOS Impecable 1kg', '7501018500016', 'SOS', 32.00, 120),
(191, 'Frijol Isadora Bayos Refritos 430g', '7501035210011', 'Isadora', 22.00, 90),
(192, 'Atún Herdez en Agua 130g', '7501003110014', 'Herdez', 21.00, 150),
(193, 'Pasta Barilla Spaghetti No. 5 500g', '7501001110013', 'Barilla', 18.50, 140),
(194, 'Mayonesa McCormick con Limón 190g', '7501003310018', 'McCormick', 28.00, 80),
(195, 'Ketchup del Monte 320g', '7501003310100', 'Del Monte', 19.00, 75),
(196, 'Salsa Valentína Etiqueta Amarilla 370ml', '7501013410013', 'Valentina', 16.50, 200),
(197, 'Chiles Jalapeños La Costeña 220g', '7501017010011', 'La Costeña', 15.00, 180),
(198, 'Sal Sol Sal de Mar 1kg', '7501001510011', 'Sal Sol', 18.00, 100),
(199, 'Azúcar Zulka Estándar 1kg', '7501005110012', 'Zulka', 34.00, 150),
(200, 'Café Nescafé Clásico 120g', '7501058610012', 'Nescafé', 85.00, 60),
(201, 'Té McCormick Manzanilla 25 sobres', '7501003320017', 'McCormick', 24.00, 50),
(202, 'Chocolate Abuelita 6 tablillas 540g', '7501058620101', 'Nestlé', 92.00, 45),
(203, 'Cereal Zucaritas Kellogg 600g', '7501008010012', 'Kellogg', 72.00, 55),
(204, 'Harina Maseca 1kg', '7501005110029', 'Maseca', 24.00, 250),
(205, 'Harina de Trigo San Antonio 1kg', '7501005110036', 'San Antonio', 21.00, 100),
(206, 'Consomé de Pollo Knorr 8 cubos', '7501005110043', 'Knorr', 14.50, 200),
(207, 'Sopa Maruchan Instant Lunch Pollo 64g', '041789001217', 'Maruchan', 16.00, 300),
(208, 'Mermelada McCormick Fresa 270g', '7501003330016', 'McCormick', 38.00, 50),
(209, 'Cajeta Coronado Quemada 370g', '7501005110050', 'Coronado', 65.00, 40),
(210, 'Crema de Cacahuate Skippy 462g', '037600110303', 'Skippy', 85.00, 20),
(211, 'Vinagre Blanco La Costeña 533ml', '7501017010103', 'La Costeña', 14.00, 80),
(212, 'Aceitunas Búfalo con Hueso 190g', '7501013410105', 'Búfalo', 26.00, 40),
(213, 'Mostaza McCormick 210g', '7501003310117', 'McCormick', 18.00, 60),
(214, 'Puré de Tomate Del Fuerte 210g', '7501001110105', 'Del Fuerte', 9.50, 150),
(215, 'Granola Kellogg 400g', '7501008010104', 'Kellogg', 55.00, 35),
(216, 'Avena Quaker 3-minutos 400g', '7501008010203', 'Quaker', 28.00, 80),
(217, 'Mole Doña María 235g', '7501003110106', 'Herdez', 42.00, 65),
(218, 'Pan Molido Bimbo 175g', '7501000114504', 'Bimbo', 24.00, 90),
(219, 'Sardinas en Tomate Pescador 425g', '7501003110205', 'Pescador', 38.00, 50),
(220, 'Elote Dorado Herdez 220g', '7501003110304', 'Herdez', 16.50, 100),
(221, 'Ensalada de Verduras Herdez 220g', '7501003110403', 'Herdez', 17.50, 90),
(222, 'Champignones La Costeña 186g', '7501017010202', 'La Costeña', 22.00, 70),
(223, 'Lentejas SOS 500g', '7501018500108', 'SOS', 24.00, 60),
(224, 'Aceite de Oliva Extra Virgen Carbonell 250ml', '8410010000017', 'Carbonell', 95.00, 20),
(225, 'Miel Carlota 300g', '7501003110502', 'Herdez', 68.00, 30);
PRINT 'Insertando registros (Lote 6: Higiene)...';
INSERT INTO dbo.Producto (ProductoID, Nombre, SKU, Marca, Precio, Stock) VALUES 
(226, 'Jabón Zote Blanco 400g', '7501026000010', 'La Corona', 22.00, 200),
(227, 'Detergente Ariel Power Liquid 1L', '7501001110015', 'Ariel', 65.00, 80),
(228, 'Suavizante Downy Libre Enjuague 800ml', '7501001120014', 'Downy', 42.00, 90),
(229, 'Limpiador Fabuloso Fresca Lavanda 1L', '7501001130013', 'Fabuloso', 28.00, 150),
(230, 'Cloro Cloralex El Rendidor 950ml', '7501001140012', 'Cloralex', 18.50, 200),
(231, 'Papel Higiénico Regio Luxury 4 rollos', '7501001150011', 'Regio', 35.00, 120),
(232, 'Servilletas Pétalo 100 pzas', '7501001160010', 'Pétalo', 24.00, 100),
(233, 'Shampoo Pantene Restauración 400ml', '7501001170019', 'Pantene', 78.00, 60),
(234, 'Jabón de Tocador Palmolive Naturals 150g', '7501001180018', 'Palmolive', 19.50, 140),
(235, 'Pasta Dental Colgate Triple Acción 75ml', '7501001190017', 'Colgate', 32.00, 100),
(236, 'Desodorante Speed Stick 50g', '7501001200013', 'Speed Stick', 55.00, 80),
(237, 'Rastrillo Gillette Prestobarba 3 (1 pza)', '7501001210012', 'Gillette', 26.00, 150),
(238, 'Toallas Femeninas Saba Confort 10 pzas', '7501001220011', 'Saba', 34.00, 100),
(239, 'Pañales Huggies Ultra Comfort Etapa 4 (10 pzas)', '7501001230010', 'Huggies', 85.00, 40),
(240, 'Toallitas Húmedas Kirkland 100 pzas', '096619000010', 'Kirkland', 55.00, 50),
(241, 'Lavatrastes Axion Limón 400ml', '7501001240019', 'Axion', 26.00, 120),
(242, 'Esponja Scotch-Brite (1 pza)', '7501001250018', 'Scotch-Brite', 15.00, 200),
(243, 'Escoba Económica', '7501001260017', 'Generico', 45.00, 30),
(244, 'Fibras Metálicas Scotch-Brite (2 pzas)', '7501001270016', 'Scotch-Brite', 18.00, 100),
(245, 'Incienso Satya Nag Champa (Paquete)', '7501001280015', 'Satya', 35.00, 40),
(246, 'Velas de Cera (Paquete 2 pzas)', '7501001290014', 'Generico', 12.00, 60),
(247, 'Crema Nivea Tarro 100ml', '7501001300010', 'Nivea', 48.00, 50),
(248, 'Alcohol Gel 70% 500ml', '7501001310019', 'Generico', 35.00, 80),
(249, 'Repelente Off! Family 177ml', '7501001320018', 'Off!', 95.00, 40),
(250, 'Protector Solar Nivea Sun 50+ 200ml', '7501001330017', 'Nivea', 210.00, 25);

    -- 3. Deshabilitar inserción manual de IDs
    SET IDENTITY_INSERT dbo.Producto OFF;

    -- 4. Sincronizar el contador de identidad
    DBCC CHECKIDENT ('dbo.Producto', RESEED, 250);

    COMMIT TRANSACTION;
    PRINT 'Seeding completado exitosamente con 250 registros.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'ERROR: Se produjo un fallo durante el proceso de seeding.';
    PRINT ERROR_MESSAGE();
END CATCH;
GO
