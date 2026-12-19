variable "prefix" {
  description = "Short unique prefix for globally-unique resource names (lowercase letters/numbers)."
  type        = string
}

variable "location" {
  description = "Azure region."
  type        = string
  default     = "westeurope"
}

variable "image_owner" {
  description = "GitHub Container Registry owner of the images (ghcr.io/<owner>/...)."
  type        = string
  default     = "ozshpigel"
}

variable "image_tag" {
  description = "Image tag to deploy (CI uses the commit SHA)."
  type        = string
  default     = "latest"
}

variable "sql_admin_password" {
  description = "Azure SQL admin password."
  type        = string
  sensitive   = true
}
