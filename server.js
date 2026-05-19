const express = require("express")
const cors = require("cors")
require("dotenv").config()
const router = require("./router")
const dbHandler = require("./dbHandler")

const Port = 3000
const server = express()

//dbHandler.fish.sync()

server.use(cors())

server.use(express.json())
server.use(express.static("public"))

server.use(router)

server.listen(Port, () => console.log("A server a következőn porton fut: " + Port))