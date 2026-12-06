import os
import time
import unittest
from selenium import webdriver
from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import Select

class GordiPosSeleniumTests(unittest.TestCase):

    @classmethod
    def setUpClass(cls):
        cls.driver = webdriver.Chrome()
        cls.driver.maximize_window()
        ruta_html = "file:///" + os.path.abspath("index.html").replace("\\", "/")
        cls.url = ruta_html

    def setUp(self):
        self.driver.get(self.url)
        time.sleep(0.6)

    def test_SEL_01_cobro_pesos_exitoso(self):
        """SEL-01: Cobro en MXN con cambio correcto"""
        pago_input = self.driver.find_element(By.ID, "pago")
        pago_input.clear()
        pago_input.send_keys("150")
        self.driver.find_element(By.ID, "btnCobrar").click()
        time.sleep(0.8)
        resultado = self.driver.find_element(By.ID, "resultado").text
        print("SEL-01 Resultado:", resultado)
        self.assertIn("Cambio: $45.00 MXN", resultado)

    def test_SEL_02_cobro_dolares_exitoso(self):
        """SEL-02: Cobro en USD (6 USD = 120 MXN) sobre total 105"""
        Select(self.driver.find_element(By.ID, "moneda")).select_by_value("USD")
        pago_input = self.driver.find_element(By.ID, "pago")
        pago_input.clear()
        pago_input.send_keys("6")
        self.driver.find_element(By.ID, "btnCobrar").click()
        time.sleep(0.8)
        resultado = self.driver.find_element(By.ID, "resultado").text
        print("SEL-02 Resultado:", resultado)
        self.assertIn("Cambio: $15.00 MXN", resultado)

    def test_SEL_03_pago_insuficiente_bloqueado(self):
        """SEL-03: Rechazo de pago menor al total"""
        pago_input = self.driver.find_element(By.ID, "pago")
        pago_input.clear()
        pago_input.send_keys("80")
        self.driver.find_element(By.ID, "btnCobrar").click()
        time.sleep(0.8)
        resultado = self.driver.find_element(By.ID, "resultado").text
        print("SEL-03 Resultado:", resultado)
        self.assertIn("Pago insuficiente", resultado)

    @classmethod
    def tearDownClass(cls):
        time.sleep(2)
        cls.driver.quit()

if __name__ == "__main__":
    unittest.main(verbosity=2)