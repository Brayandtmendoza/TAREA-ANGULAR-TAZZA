-- MariaDB dump 10.19  Distrib 10.4.32-MariaDB, for Win64 (AMD64)
--
-- Host: localhost    Database: demo_db
-- ------------------------------------------------------
-- Server version	10.4.32-MariaDB

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `categoria_pez`
--

DROP TABLE IF EXISTS `categoria_pez`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `categoria_pez` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `codigo` varchar(20) NOT NULL,
  `nombre_categoria` varchar(50) NOT NULL,
  `user_create` int(11) NOT NULL,
  `user_update` int(11) DEFAULT NULL,
  `date_created` timestamp NOT NULL DEFAULT current_timestamp(),
  `date_update` timestamp NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categoria_pez`
--

LOCK TABLES `categoria_pez` WRITE;
/*!40000 ALTER TABLE `categoria_pez` DISABLE KEYS */;
INSERT INTO `categoria_pez` VALUES (1,'DUL','Agua Dulce',1,NULL,'2026-03-01 05:53:25',NULL),(2,'SAL','Agua Salada / Marinos',1,NULL,'2026-03-01 05:53:25',NULL),(3,'TRO','Tropicales',1,NULL,'2026-03-01 05:53:25',NULL);
/*!40000 ALTER TABLE `categoria_pez` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `pez`
--

DROP TABLE IF EXISTS `pez`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `pez` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `id_categoria` int(11) NOT NULL,
  `especie` varchar(100) NOT NULL,
  `nombre_comun` varchar(100) NOT NULL,
  `color` varchar(50) NOT NULL,
  `edad_meses` int(11) NOT NULL,
  `pecera_asignada` varchar(20) NOT NULL,
  `user_create` int(11) NOT NULL,
  `user_update` int(11) DEFAULT NULL,
  `date_created` timestamp NOT NULL DEFAULT current_timestamp(),
  `date_update` timestamp NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`id`),
  KEY `fk_pez_categoria` (`id_categoria`),
  CONSTRAINT `fk_pez_categoria` FOREIGN KEY (`id_categoria`) REFERENCES `categoria_pez` (`id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `pez`
--

LOCK TABLES `pez` WRITE;
/*!40000 ALTER TABLE `pez` DISABLE KEYS */;
INSERT INTO `pez` VALUES (1,2,'Amphiprioninae','Pez Payaso','Naranja/Blanco',5,'P-A10',1,NULL,'2026-03-01 05:53:25',NULL),(2,1,'Carassius auratus','Goldfish Cometa','Dorado',12,'P-B02',1,NULL,'2026-03-01 05:53:25',NULL),(3,3,'Paracheirodon innesi','Tetra Neón','Azul/Rojo',3,'P-C05',1,NULL,'2026-03-01 05:53:25',NULL),(4,1,'Pterophyllum scalare','Pez Escalar','Plateado con rayas',8,'P-B03',1,NULL,'2026-03-01 05:53:25',NULL);
/*!40000 ALTER TABLE `pez` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping routines for database 'demo_db'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-03-01  0:54:56
